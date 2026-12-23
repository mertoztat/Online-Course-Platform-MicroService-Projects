using FluentValidation;

namespace Payment.API.Features.Payments.Create;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    private const int OrderCodeMaxLength = 50;

    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.OrderCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required")
            .MaximumLength(OrderCodeMaxLength)
            .WithMessage($"{{PropertyName}} can't be longer than {OrderCodeMaxLength} characters");

        RuleFor(x => x.BuyerId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .PrecisionScale(18, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");
    }
}
