using System.Net;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.DeleteBasket;

public class DeleteBasketCommandHandler(IBasketStore basketStore)
    : IRequestHandler<DeleteBasketCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(DeleteBasketCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketStore.GetAsync(cancellationToken);

        if (basket is null)
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        await basketStore.DeleteAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
