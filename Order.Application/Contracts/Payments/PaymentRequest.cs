namespace Order.Application.Contracts.Payments;

public record PaymentRequest(Guid OrderId, string OrderCode, Guid BuyerId, decimal Amount);
