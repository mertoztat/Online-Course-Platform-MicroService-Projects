using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Order.Infrastructure.Options;

namespace Order.Infrastructure.Identity;

public class ServiceTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<ServiceTokenOptions> options,
    TimeProvider timeProvider)
{
    private static readonly TimeSpan RenewBefore = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim _lock = new(1, 1);
    private string? _token;
    private DateTimeOffset _renewAt;

    public async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            if (_token is not null && timeProvider.GetUtcNow() < _renewAt)
            {
                return _token;
            }

            var settings = options.Value;
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = settings.ClientId,
                ["client_secret"] = settings.ClientSecret
            });

            using var client = httpClientFactory.CreateClient(nameof(ServiceTokenProvider));
            using var response = await client.PostAsync(settings.TokenUrl, form, cancellationToken);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken)
                       ?? throw new HttpRequestException("The token endpoint answered without a token");

            _token = body.AccessToken;
            _renewAt = timeProvider.GetUtcNow().AddSeconds(body.ExpiresIn) - RenewBefore;

            return _token;
        }
        finally
        {
            _lock.Release();
        }
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}
