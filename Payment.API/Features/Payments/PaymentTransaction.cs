namespace Payment.API.Features.Payments;

public sealed record PaymentTransaction(
    Guid Id,
    Guid OrderId,
    string OrderCode,
    Guid BuyerId,
    decimal Amount,
    DateTimeOffset Created);
