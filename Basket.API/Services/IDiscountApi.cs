using Refit;

namespace Basket.API.Services;

public interface IDiscountApi
{
    [Get("/api/v1/discounts/{code}")]
    Task<IApiResponse<DiscountResponse>> GetByCodeAsync(string code, CancellationToken cancellationToken);
}

public record DiscountResponse(DiscountBody? Data);

public record DiscountBody(string Code, decimal Rate);
