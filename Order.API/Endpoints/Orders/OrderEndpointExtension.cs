using MicroService.Shared.Extension;

namespace Order.API.Endpoints.Orders;

public static class OrderEndpointExtension
{
    public static void AddOrderGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Orders")
            .CreateOrderGroupItemEndpoint();
    }
}
