using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Order.API.Endpoints.Orders;

public static class OrderEndpointExtension
{
    public static void AddOrderGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Orders")
            // every endpoint of the group needs the token of a user
            .RequireAuthorization(AuthPolicies.User)
            .CreateOrderGroupItemEndpoint()
            .GetAllOrdersGroupItemEndpoint()
            .GetOrderByIdGroupItemEndpoint();
    }
}
