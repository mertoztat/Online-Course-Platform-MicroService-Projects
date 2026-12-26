namespace MicroService.Shared.Identity;

public static class KeycloakClaims
{
    public const string UserId = "sub";
    public const string UserName = "preferred_username";

    // only the token of a service (client credentials) has it
    public const string ClientId = "client_id";

    // {"roles":["admin", ...]}, it is opened into one "roles" claim per role
    public const string RealmAccess = "realm_access";
    public const string Roles = "roles";
}
