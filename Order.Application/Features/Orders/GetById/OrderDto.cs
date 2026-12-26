using Order.Application.Features.Orders.Create;

namespace Order.Application.Features.Orders.GetById;

public record OrderDto(
    Guid Id,
    string Code,
    string Status,
    DateTime Created,
    AddressDto Address,
    List<OrderItemDto> Items,
    decimal? DiscountRate,
    decimal TotalPrice,
    decimal TotalPriceWithAppliedDiscount,
    Guid? PaymentId);

public record OrderItemDto(Guid ProductId, string ProductName, decimal UnitPrice, decimal DiscountedPrice);
