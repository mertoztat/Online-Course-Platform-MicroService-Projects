using FluentValidation;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public class ApplyCouponCommandValidator : AbstractValidator<ApplyCouponCommand>
{
    public ApplyCouponCommandValidator()
    {
        RuleFor(x => x.Coupon)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .MaximumLength(50).WithMessage("{PropertyName} can't be longer than {MaxLength} characters");
    }
}
