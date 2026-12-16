using AutoMapper;
using Basket.API.Features.Baskets.Dtos;

namespace Basket.API.Features.Baskets;

// no business logic here: every value (totals, IsApplyDiscount ...) is calculated by BasketData
public class BasketMapping : Profile
{
    public BasketMapping()
    {
        CreateMap<BasketItem, BasketItemDto>();
        CreateMap<BasketData, BasketDto>();
    }
}
