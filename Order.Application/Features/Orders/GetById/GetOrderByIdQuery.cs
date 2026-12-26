using System.Net;
using MediatR;
using MicroService.Shared;
using Order.Application.Contracts.Persistence;
using Order.Application.Features.Orders.Create;
using Order.Domain.Entities;

namespace Order.Application.Features.Orders.GetById;

public record GetOrderByIdQuery(Guid Id, Guid BuyerId) : IRequestByServiceResult<OrderDto>;

public class GetOrderByIdQueryHandler(IGenericRepository<PurchaseOrder> orders)
    : IRequestHandler<GetOrderByIdQuery, ServiceResult<OrderDto>>
{
    public async Task<ServiceResult<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken);

        // the order of another buyer gets the same answer as an unknown one: a 403 would say that the order exists
        if (order is null || order.BuyerId != request.BuyerId)
        {
            return ServiceResult<OrderDto>.Error("Order not found", HttpStatusCode.NotFound,
                $"The order with id {request.Id} was not found");
        }

        return ServiceResult<OrderDto>.SuccessAsOk(ToDto(order));
    }

    private static OrderDto ToDto(PurchaseOrder order)
    {
        var address = new AddressDto(order.Address.Line, order.Address.District, order.Address.City,
            order.Address.ZipCode);

        var items = order.Items
            .Select(x => new OrderItemDto(x.ProductId, x.ProductName, x.UnitPrice, x.DiscountedPrice(order.DiscountRate)))
            .ToList();

        return new OrderDto(order.Id, order.Code, order.Status.ToString(), order.Created, address, items,
            order.DiscountRate?.Value, order.TotalPrice, order.TotalPriceWithAppliedDiscount, order.PaymentId);
    }
}
