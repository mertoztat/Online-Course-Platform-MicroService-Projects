using Basket.API.Features.Baskets.AddBasketItem;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets;

public static class BasketEndpointExtension
{
    public static void AddBasketGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Basket")
            .AddBasketItemGroupItemEndpoint();
    }
}
