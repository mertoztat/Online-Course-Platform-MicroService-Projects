using MicroService.Shared.Extension;
using MicroService.Shared.Identity;
using Payment.API.Features.Payments.Create;
using Payment.API.Features.Payments.GetByOrder;

namespace Payment.API.Features.Payments;

public static class PaymentEndpointExtension
{
    public static void AddPaymentGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Payments")
            .RequireAuthorization(AuthPolicies.OrderService)
            .CreatePaymentGroupItemEndpoint()
            .GetPaymentByOrderGroupItemEndpoint();
    }
}
