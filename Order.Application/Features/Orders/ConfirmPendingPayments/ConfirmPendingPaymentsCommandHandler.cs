using MassTransit;
using MediatR;
using MicroService.Bus.Events;
using MicroService.Shared;
using Microsoft.Extensions.Logging;
using Order.Application.Contracts.Payments;
using Order.Application.Contracts.Persistence;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.Exceptions;
using ConcurrencyException = Order.Application.Contracts.Persistence.ConcurrencyException;

namespace Order.Application.Features.Orders.ConfirmPendingPayments;

public class ConfirmPendingPaymentsCommandHandler(
    IOrderQueries orderQueries,
    IGenericRepository<PurchaseOrder> orders,
    IPaymentService paymentService,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    TimeProvider timeProvider,
    ILogger<ConfirmPendingPaymentsCommandHandler> logger)
    : IRequestHandler<ConfirmPendingPaymentsCommand, ServiceResult<ConfirmPendingPaymentsResponse>>
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromMinutes(1);

    public async Task<ServiceResult<ConfirmPendingPaymentsResponse>> Handle(ConfirmPendingPaymentsCommand request,
        CancellationToken cancellationToken)
    {
        var waitingOrders = await orderQueries.GetWaitingForPaymentAsync(cancellationToken);
        var createdBefore = timeProvider.GetUtcNow().UtcDateTime - GracePeriod;
        var runAgain = false;

        foreach (var waiting in waitingOrders)
        {
            if (waiting.Created > createdBefore)
            {
                runAgain = true;
                continue;
            }

            try
            {
                await ConfirmAsync(waiting.Id, cancellationToken);
            }
            catch (PaymentRequestFailedException exception)
            {
                logger.LogWarning(exception, "The payment of the order {OrderId} could not be checked", waiting.Id);
                runAgain = true;
            }
            catch (ConcurrencyException)
            {
                runAgain = true;
            }
            catch (DomainException exception)
            {
                logger.LogError(exception, "The order {OrderId} could not be marked as paid", waiting.Id);
            }
        }

        return ServiceResult<ConfirmPendingPaymentsResponse>.SuccessAsOk(new ConfirmPendingPaymentsResponse(runAgain));
    }

    private async Task ConfirmAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var payment = await paymentService.FindByOrderAsync(orderId, cancellationToken);

        if (payment is null)
        {
            return;
        }

        var order = await orders.GetByIdAsync(orderId, cancellationToken);

        if (order is null || order.Status != OrderStatus.WaitingForPayment)
        {
            return;
        }

        if (payment.BuyerId != order.BuyerId || payment.Amount != order.TotalPriceWithAppliedDiscount)
        {
            logger.LogError("The payment {PaymentId} doesn't match the order {OrderId}", payment.Id, order.Id);
            return;
        }

        order.MarkAsPaid(payment.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new OrderCreatedEvent(order.Id, order.BuyerId, order.CouponCode),
            cancellationToken);

        logger.LogInformation("The waiting order {OrderId} was marked as paid", order.Id);
    }
}
