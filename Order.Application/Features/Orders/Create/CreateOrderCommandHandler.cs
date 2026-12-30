using System.Net;
using MassTransit;
using MediatR;
using MicroService.Bus.Events;
using MicroService.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    IPublishEndpoint publishEndpoint,
    IPendingPaymentSignal pendingPaymentSignal,
    TimeProvider timeProvider,
    ILogger<CreateOrderCommandHandler> logger)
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
        pendingPaymentSignal.Notify();

        Guid paymentId;

        try
        {
            paymentId = await paymentService.PayAsync(
                new PaymentRequest(order.Id, order.Code, order.BuyerId, order.TotalPriceWithAppliedDiscount),
                cancellationToken);
        }
        catch (PaymentRequestFailedException exception)
        {
            // the answer to the buyer has no technical detail, so the reason is kept in the log
            logger.LogError(exception, "The payment of the order {OrderId} failed", order.Id);

            return PaymentNotConfirmed(order);
        }

        order.MarkAsPaid(paymentId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new OrderCreatedEvent(order.Id, order.BuyerId, order.CouponCode),
            cancellationToken);

        var response = new CreateOrderResponse(order.Id, order.Code, order.TotalPrice,
            order.TotalPriceWithAppliedDiscount);

        return ServiceResult<CreateOrderResponse>.SuccessAsCreated(response, $"/api/v1/orders/{order.Id}");
    }

    // the order is already saved, so the answer says which one it is. "Not confirmed" and not "failed":
    // after a timeout the payment may have been taken anyway.
    // 502 and not 503 (the answer of an unavailable basket): there nothing was saved, here an order exists
    private static ServiceResult<CreateOrderResponse> PaymentNotConfirmed(PurchaseOrder order)
    {
        var problem = new ProblemDetails
        {
            Title = "The payment could not be confirmed",
            Detail = $"The order {order.Code} is saved and is waiting for the payment",
            Status = (int)HttpStatusCode.BadGateway,
            Extensions =
            {
                ["orderId"] = order.Id,
                ["orderCode"] = order.Code
            }
        };

        return ServiceResult<CreateOrderResponse>.Error(problem, HttpStatusCode.BadGateway);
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
            order.ApplyDiscount(new Percentage(discountRate), basket.CouponCode);
        }

        return order;
    }
}
