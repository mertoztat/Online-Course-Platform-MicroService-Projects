using System.Net;
using MediatR;
using Microsoft.Extensions.Logging;
using MicroService.Shared;
using Order.Application.Contracts.Persistence;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Features.Orders.RejectPayment;

public class RejectOrderPaymentCommandHandler(
    IGenericRepository<PurchaseOrder> orders,
    IUnitOfWork unitOfWork,
    ILogger<RejectOrderPaymentCommandHandler> logger)
    : IRequestHandler<RejectOrderPaymentCommand, ServiceResult>
{
    private const int MaxAttempts = 3;

    public async Task<ServiceResult> Handle(RejectOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                return await RejectAsync(request, cancellationToken);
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

    private async Task<ServiceResult> RejectAsync(RejectOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            return ServiceResult.SuccessAsNoContent();
        }

        if (order.Status == OrderStatus.Paid)
        {
            logger.LogError(
                "The payment of the order {OrderId} was reported as failed ({Reason}) but the order is already paid by {PaymentId}",
                order.Id, request.Reason, order.PaymentId);

            return ServiceResult.Error("The order is already paid", HttpStatusCode.Conflict,
                $"The order {order.Code} is already paid, it can't be cancelled");
        }

        order.Cancel();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogWarning("The order {OrderId} was cancelled because its payment failed: {Reason}", order.Id, request.Reason);

        return ServiceResult.SuccessAsNoContent();
    }
}
