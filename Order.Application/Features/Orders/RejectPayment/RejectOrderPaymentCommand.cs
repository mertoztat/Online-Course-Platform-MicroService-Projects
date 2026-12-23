using MicroService.Shared;

namespace Order.Application.Features.Orders.RejectPayment;

public record RejectOrderPaymentCommand(Guid OrderId, string Reason) : IRequestByServiceResult;
