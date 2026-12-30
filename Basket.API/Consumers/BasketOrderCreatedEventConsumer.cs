using Basket.API.Repositories;
using MassTransit;
using MicroService.Bus.Events;

namespace Basket.API.Consumers;

public class BasketOrderCreatedEventConsumer(
    IBasketStore basketStore,
    ILogger<BasketOrderCreatedEventConsumer> logger)
    : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;

        await basketStore.DeleteAsync(message.UserId, context.CancellationToken);

        logger.LogInformation("The basket of the user {UserId} was deleted after the order {OrderId}",
            message.UserId, message.OrderId);
    }
}
