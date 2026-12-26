using MicroService.Shared.Extension;
using Payment.API.Features.Payments.Create;

namespace Payment.API.Features.Payments;

public static class PaymentEndpointExtension
{
    public static void AddPaymentGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Payments")
            // every payment endpoint needs a valid token (default scheme: Bearer)
            .RequireAuthorization()
            .CreatePaymentGroupItemEndpoint();
    }
}
