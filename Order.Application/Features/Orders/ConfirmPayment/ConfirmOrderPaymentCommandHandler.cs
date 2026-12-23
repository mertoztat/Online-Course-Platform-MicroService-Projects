using System.Net;
using MediatR;
using Microsoft.Extensions.Logging;
using MicroService.Shared;
using Order.Application.Contracts.Persistence;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Features.Orders.ConfirmPayment;

public class ConfirmOrderPaymentCommandHandler(
    IGenericRepository<PurchaseOrder> orders,
    IUnitOfWork unitOfWork,
    ILogger<ConfirmOrderPaymentCommandHandler> logger)
    : IRequestHandler<ConfirmOrderPaymentCommand, ServiceResult>
{
    private const int MaxAttempts = 3;

    public async Task<ServiceResult> Handle(ConfirmOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                return await ConfirmAsync(request, cancellationToken);
            }
            catch (ConcurrencyException)
            {
                logger.LogWarning("The order {OrderId} was changed at the same time, attempt {Attempt} of {MaxAttempts}",
                    request.OrderId, attempt, MaxAttempts);
            }
        }

        return ServiceResult.Error("The order is being changed", HttpStatusCode.Conflict,
            "The order was changed at the same time, try again");
    }

    private async Task<ServiceResult> ConfirmAsync(ConfirmOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        if (order.Status == OrderStatus.Paid)
        {
            return order.PaymentId == request.PaymentId
                ? ServiceResult.SuccessAsNoContent()
                : PaidWithAnotherPayment(order, request);
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            logger.LogError(
                "REFUND NEEDED: payment {PaymentId} of {PaidAmount} arrived for the cancelled order {OrderId}",
                request.PaymentId, request.PaidAmount, order.Id);

            return ServiceResult.Error("The order is cancelled", HttpStatusCode.Conflict,
                $"The order {order.Code} is cancelled, it can't be paid");
        }

        if (request.PaidAmount != order.TotalPriceWithAppliedDiscount)
        {
            logger.LogError(
                "Payment {PaymentId} of the order {OrderId} was {PaidAmount} but the order is {OrderAmount}",
                request.PaymentId, order.Id, request.PaidAmount, order.TotalPriceWithAppliedDiscount);

            return ServiceResult.Error("The paid amount is wrong", HttpStatusCode.Conflict,
                $"The order {order.Code} is {order.TotalPriceWithAppliedDiscount} but {request.PaidAmount} was paid");
        }

        order.MarkAsPaid(request.PaymentId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }

    private ServiceResult PaidWithAnotherPayment(PurchaseOrder order, ConfirmOrderPaymentCommand request)
    {
        logger.LogError(
            "REFUND NEEDED: payment {PaymentId} arrived for the order {OrderId} that is already paid by {PaidWith}",
            request.PaymentId, order.Id, order.PaymentId);

        return ServiceResult.Error("The order is already paid", HttpStatusCode.Conflict,
            $"The order {order.Code} is already paid with another payment");
    }
}
