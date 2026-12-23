namespace Order.Application.Contracts.Baskets;

public interface IBasketService
{
    // a buyer without a basket has an empty one (BasketSnapshot.Empty).
    // Throws BasketUnavailableException when the basket service can't be reached or doesn't answer as expected
    Task<BasketSnapshot> GetBasketAsync(Guid buyerId, CancellationToken cancellationToken);
}
