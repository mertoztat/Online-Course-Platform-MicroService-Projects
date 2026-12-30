using System.Net;
using AutoMapper;
using Discount.API.Features.Discounts.Dtos;
using Discount.API.Repositories;
using MediatR;
using MicroService.Shared;
using MicroService.Shared.Identity;
using Microsoft.EntityFrameworkCore;

namespace Discount.API.Features.Discounts.GetByCode;

public record GetByCodeDiscountQuery(string Code) : IRequestByServiceResult<DiscountDto>;

public class GetByCodeDiscountQueryHandler(AppDbContext context, IMapper mapper, ICurrentUser currentUser)
    : IRequestHandler<GetByCodeDiscountQuery, ServiceResult<DiscountDto>>
{
    public async Task<ServiceResult<DiscountDto>> Handle(GetByCodeDiscountQuery request,
        CancellationToken cancellationToken)
    {
        // discount codes are case insensitive: they are stored in upper case
        var code = request.Code.Trim().ToUpperInvariant();

        var discountCode = await context.DiscountCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

        if (discountCode is null || discountCode.BelongsToAnother(currentUser.UserId))
        {
            return ServiceResult<DiscountDto>.Error("Discount code not found", HttpStatusCode.NotFound,
                $"The discount code {code} was not found");
        }

        // an expired code exists but can't be used anymore
        if (discountCode.Expired <= DateTime.UtcNow)
        {
            return ServiceResult<DiscountDto>.Error("Discount code expired", HttpStatusCode.BadRequest,
                $"The discount code {code} expired at {discountCode.Expired:u}");
        }

        if (discountCode.IsUsedBy(currentUser.UserId))
        {
            return ServiceResult<DiscountDto>.Error("Discount code already used", HttpStatusCode.BadRequest,
                $"The discount code {code} can be used only once");
        }

        var discountDto = mapper.Map<DiscountDto>(discountCode);

        return ServiceResult<DiscountDto>.SuccessAsOk(discountDto);
    }
}
