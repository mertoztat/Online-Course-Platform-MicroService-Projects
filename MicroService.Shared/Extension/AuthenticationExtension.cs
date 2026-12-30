using System.Security.Claims;
using System.Text.Json;
using MicroService.Shared.Identity;
using MicroService.Shared.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace MicroService.Shared.Extension;

// Checks the Keycloak token of a request. Each service gives its own audience in the "JwtOptions" section.
// An endpoint is only protected when it also says .RequireAuthorization().
public static class AuthenticationExtension
{
    // tolerated clock difference between servers. The default is 5 minutes, as long as the whole life of our token.
    private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(30);

    public static IServiceCollection AddAuthenticationExt(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(nameof(JwtOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, options) =>
            {
                var jwt = options.Value;

                // the public keys that verify the signature are found through this document
                bearer.MetadataAddress = jwt.MetadataAddress
                                         ?? $"{jwt.Issuer.TrimEnd('/')}/.well-known/openid-configuration";
                bearer.RequireHttpsMetadata = jwt.RequireHttpsMetadata;
                // the claims keep the names they have in the token ("sub" stays "sub")
                bearer.MapInboundClaims = false;

                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    // 1. signature
                    ValidateIssuerSigningKey = true,
                    RequireSignedTokens = true,
                    // 2. audience
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    // 3. issuer
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    // 4. lifetime
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = ClockSkew,

                    NameClaimType = KeycloakClaims.UserName,
                    RoleClaimType = KeycloakClaims.Roles
                };

                bearer.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        AddRoleClaims(context.Principal);
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthPolicies.User, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context => !context.User.HasClaim(x => x.Type == KeycloakClaims.ClientId)));

            options.AddPolicy(AuthPolicies.Admin, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(AuthPolicies.Admin));

            options.AddPolicy(AuthPolicies.OrderService, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(KeycloakClaims.ClientId, "order.api"));
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }

    // Keycloak puts the roles inside "realm_access", .NET expects one claim per role
    private static void AddRoleClaims(ClaimsPrincipal? principal)
    {
        if (principal?.Identity is not ClaimsIdentity identity ||
            identity.FindFirst(KeycloakClaims.RealmAccess)?.Value is not { } realmAccess)
        {
            return;
        }

        using var json = JsonDocument.Parse(realmAccess);

        if (!json.RootElement.TryGetProperty(KeycloakClaims.Roles, out var roles))
        {
            return;
        }

        foreach (var role in roles.EnumerateArray())
        {
            identity.AddClaim(new Claim(KeycloakClaims.Roles, role.GetString()!));
        }
    }
}
