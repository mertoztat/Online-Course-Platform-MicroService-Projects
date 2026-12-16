using System.Net;
using System.Text.Json;
using Basket.API.Constants;
using MediatR;
using MicroService.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Features.Baskets.AddBasketItem;

public class AddBasketCommandHandler(IDistributedCache distributedCache)
    : IRequestHandler<AddBasketCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(AddBasketCommand request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

        var basketAsJson = await distributedCache.GetStringAsync(cacheKey, cancellationToken);

        var basket = string.IsNullOrEmpty(basketAsJson)
            ? new BasketData()
            : JsonSerializer.Deserialize<BasketData>(basketAsJson) ?? new BasketData();

        // a course can only be bought once, so it can't be added to the basket twice
        if (basket.Items.Any(x => x.CourseId == request.CourseId))
        {
            return ServiceResult.Error("Course already in basket", HttpStatusCode.BadRequest,
                $"The course with id {request.CourseId} is already in the basket");
        }

        basket.Items.Add(new BasketItem(request.CourseId, request.CourseName, request.CoursePrice,
            request.ImageUrl));

        // if a coupon is already applied, the new item gets the discount too
        basket.ApplyAvailableDiscount();

        await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(basket), cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
