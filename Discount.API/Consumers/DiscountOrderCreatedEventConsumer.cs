using System.Security.Cryptography;
using Discount.API.Features.Discounts;
using Discount.API.Repositories;
using MassTransit;
using MicroService.Bus.Events;
using Microsoft.EntityFrameworkCore;

namespace Discount.API.Consumers;

public class DiscountOrderCreatedEventConsumer(
    AppDbContext dbContext,
    ILogger<DiscountOrderCreatedEventConsumer> logger)
    : IConsumer<OrderCreatedEvent>
{
    private const decimal Rate = 10;
    private const int CodeLength = 10;
    private const string CodeCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;

        await MarkCouponAsUsedAsync(message, context.CancellationToken);

        if (await dbContext.DiscountCodes.AnyAsync(x => x.Id == message.OrderId, context.CancellationToken))
        {
            logger.LogInformation("The order {OrderId} already has a discount code", message.OrderId);
            return;
        }

        var created = DateTime.UtcNow;

        var discountCode = new DiscountCode
        {
            Id = message.OrderId,
            UserId = message.UserId,
            Rate = Rate,
            Code = RandomNumberGenerator.GetString(CodeCharacters, CodeLength),
            Created = created,
            Expired = created.AddMonths(1)
        };

        await dbContext.DiscountCodes.AddAsync(discountCode, context.CancellationToken);
        await dbContext.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("A discount code was created for the user {UserId} after the order {OrderId}",
            message.UserId, message.OrderId);
    }

    private async Task MarkCouponAsUsedAsync(OrderCreatedEvent message, CancellationToken cancellationToken)
    {
        if (message.CouponCode is null)
        {
            return;
        }

        var code = message.CouponCode.Trim().ToUpperInvariant();
        var coupon = await dbContext.DiscountCodes.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

        if (coupon is null || coupon.IsUsedBy(message.UserId))
        {
            return;
        }

        coupon.MarkAsUsedBy(message.UserId);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("The coupon of the order {OrderId} was marked as used by the user {UserId}",
            message.OrderId, message.UserId);
    }
}
