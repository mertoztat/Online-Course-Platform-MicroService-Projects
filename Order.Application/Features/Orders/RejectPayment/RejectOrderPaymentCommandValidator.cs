using FluentValidation;

namespace Order.Application.Features.Orders.RejectPayment;

public class RejectOrderPaymentCommandValidator : AbstractValidator<RejectOrderPaymentCommand>
{
    private const int ReasonMaxLength = 500;

    public RejectOrderPaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required")
            .MaximumLength(ReasonMaxLength).WithMessage($"{{PropertyName}} can't be longer than {ReasonMaxLength} characters");
    }
}
