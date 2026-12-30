namespace MicroService.Shared.Identity;

// usage: .RequireAuthorization(AuthPolicies.Admin)
public static class AuthPolicies
{
    // the token of a signed-in person, not the token of a service (client credentials)
    public const string User = "user";

    // the token has the realm role "admin"
    public const string Admin = "admin";

    public const string OrderService = "order-service";
}
