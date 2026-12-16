using MicroService.Shared;

namespace Basket.API.Features.Baskets.ApplyCoupon;

// DiscountRate is a percentage: 20 => 20% off
public record ApplyCouponCommand(string Coupon, decimal DiscountRate) : IRequestByServiceResult;
