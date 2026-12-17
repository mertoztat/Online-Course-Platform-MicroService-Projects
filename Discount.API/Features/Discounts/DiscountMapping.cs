using AutoMapper;
using Discount.API.Features.Discounts.Dtos;

namespace Discount.API.Features.Discounts;

public class DiscountMapping : Profile
{
    public DiscountMapping()
    {
        CreateMap<DiscountCode, DiscountDto>();
    }
}
