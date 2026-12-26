using Basket.API.Features.Baskets.AddBasketItem;
using Basket.API.Features.Baskets.ApplyCoupon;
using Basket.API.Features.Baskets.DeleteBasket;
using Basket.API.Features.Baskets.DeleteBasketItem;
using Basket.API.Features.Baskets.GetBasket;
using Basket.API.Features.Baskets.RemoveCoupon;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets;

public static class BasketEndpointExtension
{
    public static void AddBasketGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Basket")
            // every endpoint of the group needs the token of a user
            .RequireAuthorization(AuthPolicies.User)
            .AddBasketItemGroupItemEndpoint()
            .DeleteBasketItemGroupItemEndpoint()
            .DeleteBasketGroupItemEndpoint()
            .ApplyCouponGroupItemEndpoint()
            .RemoveCouponGroupItemEndpoint()
            .GetBasketGroupItemEndpoint();
    }
}
