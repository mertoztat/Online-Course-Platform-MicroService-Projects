using System.Net;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.DeleteBasketItem;

public class DeleteBasketItemCommandHandler(IBasketStore basketStore)
    : IRequestHandler<DeleteBasketItemCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(DeleteBasketItemCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketStore.GetAsync(cancellationToken);

        if (basket is null)
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        var basketItem = basket.Items.FirstOrDefault(x => x.CourseId == request.CourseId);

        if (basketItem is null)
        {
            return ServiceResult.Error("Basket item not found", HttpStatusCode.NotFound,
                $"The course with id {request.CourseId} is not in the basket");
        }

        basket.Items.Remove(basketItem);

        // an empty basket is not kept
        if (basket.Items.Count == 0)
        {
            await basketStore.DeleteAsync(cancellationToken);
        }
        else
        {
            await basketStore.SaveAsync(basket, cancellationToken);
        }

        return ServiceResult.SuccessAsNoContent();
    }
}
