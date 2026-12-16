using FluentValidation;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public class ApplyCouponCommandValidator : AbstractValidator<ApplyCouponCommand>
{
    public ApplyCouponCommandValidator()
    {
        RuleFor(x => x.Coupon)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .MaximumLength(50).WithMessage("{PropertyName} can't be longer than {MaxLength} characters");

        RuleFor(x => x.DiscountRate)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("{PropertyName} can't be greater than 100")
            .PrecisionScale(5, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");
    }
}
