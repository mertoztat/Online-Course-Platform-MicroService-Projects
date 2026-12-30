using Basket.API.Features.Baskets;

namespace Basket.API.Repositories;

// reads and writes the basket of the current user, handlers don't know how or where it is stored
public interface IBasketStore
{
    // null when the user doesn't have a basket
    Task<BasketData?> GetAsync(CancellationToken cancellationToken);

    Task SaveAsync(BasketData basket, CancellationToken cancellationToken);

    Task DeleteAsync(CancellationToken cancellationToken);

    Task DeleteAsync(Guid userId, CancellationToken cancellationToken);
}
