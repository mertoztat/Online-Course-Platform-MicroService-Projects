using System.Net;
using Basket.API.Repositories;
using Basket.API.Services;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.AddBasketItem;

public class AddBasketCommandHandler(IBasketStore basketStore, ICatalogApi catalogApi)
    : IRequestHandler<AddBasketCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(AddBasketCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketStore.GetAsync(cancellationToken) ?? new BasketData();

        // a course can only be bought once, so it can't be added to the basket twice
        if (basket.Items.Any(x => x.CourseId == request.CourseId))
        {
            return ServiceResult.Error("Course already in basket", HttpStatusCode.BadRequest,
                $"The course with id {request.CourseId} is already in the basket");
        }

        CourseBody course;

        try
        {
            using var response = await catalogApi.GetCourseAsync(request.CourseId, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ServiceResult.Error("Course not found", HttpStatusCode.NotFound,
                    $"The course with id {request.CourseId} was not found");
            }

            if (!response.IsSuccessStatusCode || response.Content?.Data is not { } data)
            {
                return CatalogUnavailable();
            }

            course = data;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
                                          exception is HttpRequestException or TaskCanceledException)
        {
            return CatalogUnavailable();
        }

        basket.Items.Add(new BasketItem(course.Id, course.Name, course.Price, course.ImageUrl));

        // if a coupon is already applied, the new item gets the discount too
        basket.ApplyAvailableDiscount();

        await basketStore.SaveAsync(basket, cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }

    private static ServiceResult CatalogUnavailable()
    {
        return ServiceResult.Error("Catalog service unavailable", HttpStatusCode.ServiceUnavailable,
            "The course couldn't be read from the catalog, try again later");
    }
}
