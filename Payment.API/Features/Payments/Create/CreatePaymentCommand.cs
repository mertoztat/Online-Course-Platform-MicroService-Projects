using MicroService.Shared;

namespace Payment.API.Features.Payments.Create;

public record CreatePaymentCommand(Guid OrderId, string OrderCode, Guid BuyerId, decimal Amount)
    : IRequestByServiceResult<CreatePaymentResponse>;
