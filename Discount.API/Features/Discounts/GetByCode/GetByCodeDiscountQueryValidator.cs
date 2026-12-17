using FluentValidation;

namespace Discount.API.Features.Discounts.GetByCode;

public class GetByCodeDiscountQueryValidator : AbstractValidator<GetByCodeDiscountQuery>
{
    private const int CodeMaxLength = 10;

    public GetByCodeDiscountQueryValidator()
    {
        // a code longer than the limit can't exist, the same (trimmed) rule as on create
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Must(code => code.Trim().Length <= CodeMaxLength)
            .WithMessage($"{{PropertyName}} can't be longer than {CodeMaxLength} characters");
    }
}
