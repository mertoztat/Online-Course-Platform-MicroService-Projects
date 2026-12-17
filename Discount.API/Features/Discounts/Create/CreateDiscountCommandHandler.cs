using System.Net;
using Discount.API.Repositories;
using MassTransit;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Discount.API.Features.Discounts.Create;

public class CreateDiscountCommandHandler(AppDbContext context)
    : IRequestHandler<CreateDiscountCommand, ServiceResult<CreateDiscountResponse>>
{
    public async Task<ServiceResult<CreateDiscountResponse>> Handle(CreateDiscountCommand request,
        CancellationToken cancellationToken)
    {
        // discount codes are case insensitive: they are stored in upper case
        var code = request.Code.Trim().ToUpperInvariant();

        var codeExists = await context.DiscountCodes.AnyAsync(x => x.Code == code, cancellationToken);

        if (codeExists)
        {
            return ServiceResult<CreateDiscountResponse>.Error("Discount code already exists", HttpStatusCode.BadRequest,
                $"The discount code {code} already exists");
        }

        var discountCode = new DiscountCode
        {
            Id = NewId.NextSequentialGuid(),
            UserId = request.UserId,
            Rate = request.Rate,
            Code = code,
            Created = DateTime.UtcNow,
            Expired = request.Expired.ToUniversalTime()
        };

        await context.DiscountCodes.AddAsync(discountCode, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CreateDiscountResponse>.SuccessAsCreated(new CreateDiscountResponse(discountCode.Id),
            $"/api/v1/discounts/{discountCode.Code}");
    }
}
