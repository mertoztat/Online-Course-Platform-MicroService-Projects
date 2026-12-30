using Microsoft.EntityFrameworkCore;
using Order.Application.Contracts.Persistence;
using Order.Application.Features.Orders.GetAll;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence.Queries;

public class OrderQueries(AppDbContext context) : IOrderQueries
{
    public async Task<OrderListDto> GetByBuyerAsync(Guid buyerId, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        var orders = context.PurchaseOrders.Where(x => x.BuyerId == buyerId);

        var totalCount = await orders.CountAsync(cancellationToken);

        var items = await orders
            .OrderByDescending(x => x.Created)
            // two orders of the same moment keep their place, otherwise one could be on two pages
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new OrderSummaryDto(x.Id, x.Code, x.Status.ToString(), x.Created, x.Items.Count,
                x.TotalPrice, x.TotalPriceWithAppliedDiscount))
            .ToListAsync(cancellationToken);

        return new OrderListDto(items, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<WaitingOrder>> GetWaitingForPaymentAsync(CancellationToken cancellationToken)
    {
        return await context.PurchaseOrders
            .Where(x => x.Status == OrderStatus.WaitingForPayment)
            .OrderBy(x => x.Created)
            .Select(x => new WaitingOrder(x.Id, x.Created))
            .ToListAsync(cancellationToken);
    }
}
