using System.Net;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.AddBasketItem;

public class AddBasketCommandHandler(IBasketStore basketStore)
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

        basket.Items.Add(new BasketItem(request.CourseId, request.CourseName, request.CoursePrice,
            request.ImageUrl));

        // if a coupon is already applied, the new item gets the discount too
        basket.ApplyAvailableDiscount();

        await basketStore.SaveAsync(basket, cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
