namespace Order.Application.Features.Orders.Create;

public record CreateOrderResponse(Guid Id, string Code, decimal TotalPrice, decimal PaidAmount);
