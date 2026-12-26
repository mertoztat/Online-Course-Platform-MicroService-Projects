using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace MicroService.Shared.Identity;

// the user of the request being handled, read from the claims of the token
public interface ICurrentUser
{
    Guid UserId { get; }
    string UserName { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsAdmin { get; }
}

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("There is no request, so there is no current user");

    // throws instead of answering an empty id: an endpoint that needs the user must be protected
    public Guid UserId => Guid.TryParse(Principal.FindFirstValue(KeycloakClaims.UserId), out var userId)
        ? userId
        : throw new InvalidOperationException("The request has no user id, protect the endpoint with a policy");

    public string UserName => Principal.FindFirstValue(KeycloakClaims.UserName) ?? string.Empty;

    public IReadOnlyList<string> Roles =>
        Principal.FindAll(KeycloakClaims.Roles).Select(x => x.Value).ToList();

    public bool IsAdmin => Principal.IsInRole(AuthPolicies.Admin);
}
