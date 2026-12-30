using Order.Application.Features.Orders.GetAll;

namespace Order.Application.Contracts.Persistence;

// reads for lists: only the needed columns are read, no order entity is loaded.
// Changes (and the detail of one order) go through IGenericRepository
public interface IOrderQueries
{
    Task<OrderListDto> GetByBuyerAsync(Guid buyerId, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<WaitingOrder>> GetWaitingForPaymentAsync(CancellationToken cancellationToken);
}
