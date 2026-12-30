using MediatR;
using Order.Application.Contracts.Payments;
using Order.Application.Features.Orders.ConfirmPendingPayments;

namespace Order.API.Jobs;

public class PendingPaymentJob(
    IServiceScopeFactory scopeFactory,
    IPendingPaymentSignal signal,
    ILogger<PendingPaymentJob> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (!await RunOnceAsync(stoppingToken))
            {
                logger.LogInformation("There is no payment to wait for, the job is paused until a new order");
                await signal.WaitAsync(stoppingToken);
                logger.LogInformation("A new order was saved, the job is running again");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task<bool> RunOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var result = await mediator.Send(new ConfirmPendingPaymentsCommand(), stoppingToken);

            return result.Data?.RunAgain ?? true;
        }
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            logger.LogError(exception, "The waiting payments could not be checked");
            return true;
        }
    }
}
