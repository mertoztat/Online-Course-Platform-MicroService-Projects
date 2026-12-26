using Discount.API.Features.Discounts.Create;
using Discount.API.Features.Discounts.GetByCode;
using MicroService.Shared.Extension;

namespace Discount.API.Features.Discounts;

public static class DiscountEndpointExtension
{
    public static void AddDiscountGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Discounts")
            // every endpoint of the group needs a valid token (default scheme: Bearer)
            .RequireAuthorization()
            .CreateDiscountGroupItemEndpoint()
            .GetByCodeDiscountGroupItemEndpoint();
    }
}
