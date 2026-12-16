using AutoMapper;
using Basket.API.Features.Baskets.Dtos;

namespace Basket.API.Features.Baskets;

public class BasketMapping : Profile
{
    public BasketMapping()
    {
        CreateMap<BasketItem, BasketItemDto>();

        
        CreateMap<BasketData, BasketDto>()
            .ForCtorParam(nameof(BasketDto.TotalPrice),
                opt => opt.MapFrom(src => src.Items.Sum(x => x.PriceByApplyDiscountRate ?? x.CoursePrice)));
    }
}
