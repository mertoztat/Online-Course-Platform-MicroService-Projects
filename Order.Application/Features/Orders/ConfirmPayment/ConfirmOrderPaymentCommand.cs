using MicroService.Shared;

namespace Order.Application.Features.Orders.ConfirmPayment;

public record ConfirmOrderPaymentCommand(Guid OrderId, Guid PaymentId, decimal PaidAmount) : IRequestByServiceResult;
