using FluentValidation;

namespace Discount.API.Features.Discounts.Create;

public class CreateDiscountCommandValidator : AbstractValidator<CreateDiscountCommand>
{
    private const int CodeMaxLength = 10;

    public CreateDiscountCommandValidator()
    {
        // the handler trims the code before saving it, so the length limit is checked on the trimmed code
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Must(code => code.Trim().Length <= CodeMaxLength)
            .WithMessage($"{{PropertyName}} can't be longer than {CodeMaxLength} characters");

        RuleFor(x => x.Rate)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            // 100 would make the order free, and an order without an amount to pay is refused
            .LessThan(100).WithMessage("{PropertyName} must be less than 100")
            .PrecisionScale(5, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");

        RuleFor(x => x.UserId)
            .NotEqual(Guid.Empty).WithMessage("{PropertyName} can't be an empty id");

        RuleFor(x => x.Expired)
            .Must(BeInTheFuture).WithMessage("{PropertyName} must be a future date");
    }

    private static bool BeInTheFuture(DateTime expired)
    {
        return expired.ToUniversalTime() > DateTime.UtcNow;
    }
}
