using Refit;

namespace Order.Infrastructure.Baskets;

public interface IBasketApi
{
    [Get("/api/v1/basket")]
    Task<IApiResponse<BasketResponse>> GetAsync(CancellationToken cancellationToken);
}

public record BasketResponse(BasketBody? Data);

public record BasketBody(List<BasketItemBody> Items, decimal? DiscountRate, bool IsApplyDiscount, string? Coupon);

public record BasketItemBody(Guid CourseId, string CourseName, decimal CoursePrice);
