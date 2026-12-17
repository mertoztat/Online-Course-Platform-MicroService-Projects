using AutoMapper;
using Basket.API.Features.Baskets.Dtos;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.GetBasket;

public class GetBasketQueryHandler(IBasketStore basketStore, IMapper mapper)
    : IRequestHandler<GetBasketQuery, ServiceResult<BasketDto>>
{
    public async Task<ServiceResult<BasketDto>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        // a user without a basket simply has an empty basket
        var basket = await basketStore.GetAsync(cancellationToken) ?? new BasketData();

        var basketDto = mapper.Map<BasketDto>(basket);

        return ServiceResult<BasketDto>.SuccessAsOk(basketDto);
    }
}
