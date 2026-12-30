using Order.Application.Contracts.Baskets;
using Refit;

namespace Order.Infrastructure.Baskets;

public class BasketService(IBasketApi basketApi) : IBasketService
{
    // the basket service reads the user from the forwarded token, so buyerId isn't sent
    public async Task<BasketSnapshot> GetBasketAsync(Guid buyerId, CancellationToken cancellationToken)
    {
        IApiResponse<BasketResponse> response;

        try
        {
            response = await basketApi.GetAsync(cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
                                          exception is HttpRequestException or TaskCanceledException)
        {
            throw new BasketUnavailableException("The basket service could not be reached", exception);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode || response.Content?.Data is not { } basket)
            {
                throw new BasketUnavailableException(
                    $"The basket service didn't answer the basket: {(int)response.StatusCode}", response.Error);
            }

            var lines = basket.Items
                .Select(x => new BasketLine(x.CourseId, x.CourseName, x.CoursePrice))
                .ToList();

            return basket.IsApplyDiscount
                ? new BasketSnapshot(lines, basket.DiscountRate, basket.Coupon)
                : new BasketSnapshot(lines, null);
        }
    }
}
