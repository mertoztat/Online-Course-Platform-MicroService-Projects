using System.Net;
using MediatR;
using MicroService.Shared;
using Order.Application.Contracts;
using Order.Application.Contracts.Baskets;
using Order.Application.Contracts.Payments;
using Order.Application.Contracts.Persistence;
using Order.Domain.Entities;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Application.Features.Orders.Create;

public class CreateOrderCommandHandler(
    IBasketService basketService,
    IPaymentService paymentService,
    IGenericRepository<PurchaseOrder> orders,
    IUnitOfWork unitOfWork,
    IIdGenerator idGenerator,
    IOrderCodeGenerator codeGenerator,
    TimeProvider timeProvider)
    : IRequestHandler<CreateOrderCommand, ServiceResult<CreateOrderResponse>>
{
    private const int MaxCodeAttempts = 3;

    public async Task<ServiceResult<CreateOrderResponse>> Handle(CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        BasketSnapshot basket;

        try
        {
            basket = await basketService.GetBasketAsync(request.BuyerId, cancellationToken);
        }
        catch (BasketUnavailableException)
        {
            return ServiceResult<CreateOrderResponse>.Error("The basket service is unavailable",
                HttpStatusCode.ServiceUnavailable, "The basket could not be read, try again later");
        }

        if (basket.Lines.Count == 0)
        {
            return ServiceResult<CreateOrderResponse>.Error("The basket is empty", HttpStatusCode.BadRequest,
                "Add a course to the basket before creating an order");
        }

        var code = await GenerateUniqueCodeAsync(cancellationToken);

        if (code is null)
        {
            return ServiceResult<CreateOrderResponse>.Error("The order code could not be generated",
                HttpStatusCode.InternalServerError, "Try again");
        }

        PurchaseOrder order;

        try
        {
            order = BuildOrder(request, code, basket);
        }
        catch (DomainException exception)
        {
            return ServiceResult<CreateOrderResponse>.Error("The order can't be created", HttpStatusCode.BadRequest,
                exception.Message);
        }

        await orders.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var paymentId = await paymentService.PayAsync(
            new PaymentRequest(order.Id, order.Code, order.BuyerId, order.TotalPriceWithAppliedDiscount),
            cancellationToken);

        order.MarkAsPaid(paymentId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CreateOrderResponse(order.Id, order.Code, order.TotalPrice,
            order.TotalPriceWithAppliedDiscount);

        return ServiceResult<CreateOrderResponse>.SuccessAsCreated(response, $"/api/v1/orders/{order.Id}");
    }

    private async Task<string?> GenerateUniqueCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxCodeAttempts; attempt++)
        {
            var code = codeGenerator.Generate();

            if (!await orders.AnyAsync(x => x.Code == code, cancellationToken))
            {
                return code;
            }
        }

        return null;
    }

    private PurchaseOrder BuildOrder(CreateOrderCommand request, string code, BasketSnapshot basket)
    {
        var address = new Address(request.Address.Line, request.Address.District, request.Address.City,
            request.Address.ZipCode);

        var order = PurchaseOrder.CreateUnPaid(idGenerator.New(), code, request.BuyerId, address,
            timeProvider.GetUtcNow().UtcDateTime);

        foreach (var line in basket.Lines)
        {
            order.AddItem(line.ProductId, line.ProductName, line.UnitPrice);
        }

        if (basket.DiscountRate is { } discountRate)
        {
            order.ApplyDiscount(new Percentage(discountRate));
        }

        return order;
    }
}
