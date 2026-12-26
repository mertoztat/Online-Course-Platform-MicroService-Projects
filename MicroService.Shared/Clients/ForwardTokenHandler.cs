using Microsoft.AspNetCore.Http;

namespace MicroService.Shared.Clients;

// copies the "Authorization" header of the request being handled to the call made to another service.
// Outside a request (e.g. a background job) there is no token to copy.
public class ForwardTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrEmpty(authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
