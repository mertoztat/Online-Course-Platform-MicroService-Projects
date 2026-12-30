using MicroService.Shared;

namespace Discount.API.Features.Discounts.Create;

// Rate is a percentage: 20 => 20% off
public record CreateDiscountCommand(string Code, decimal Rate, Guid? UserId, DateTime Expired)
    : IRequestByServiceResult<CreateDiscountResponse>;
