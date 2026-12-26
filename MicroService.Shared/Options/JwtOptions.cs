using System.ComponentModel.DataAnnotations;

namespace MicroService.Shared.Options;

public class JwtOptions
{
    // the "iss" every token must have, e.g. http://localhost:8180/realms/tenant
    [Required]
    [Url]
    public string Issuer { get; set; } = default!;

    // the name of this service, it must be in the "aud" of the token, e.g. discount.api
    [Required]
    public string Audience { get; set; } = default!;

    // only needed when Keycloak is reached through another address than the issuer (inside docker: keycloak:8080)
    [Url]
    public string? MetadataAddress { get; set; }

    // false only for local development, where Keycloak runs on http
    public bool RequireHttpsMetadata { get; set; } = true;
}
