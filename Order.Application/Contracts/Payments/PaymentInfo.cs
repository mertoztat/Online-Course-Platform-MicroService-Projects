namespace Order.Application.Contracts.Payments;

public record PaymentInfo(Guid Id, Guid BuyerId, decimal Amount);
