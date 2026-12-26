using MicroService.Shared;

namespace Basket.API.Features.Baskets.ApplyCoupon;

// only the code: the rate is read from the discount service, the client can't choose it
public record ApplyCouponCommand(string Coupon) : IRequestByServiceResult;
