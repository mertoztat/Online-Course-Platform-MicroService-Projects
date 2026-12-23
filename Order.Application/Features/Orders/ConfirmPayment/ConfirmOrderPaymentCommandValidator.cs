using FluentValidation;

namespace Order.Application.Features.Orders.ConfirmPayment;

public class ConfirmOrderPaymentCommandValidator : AbstractValidator<ConfirmOrderPaymentCommand>
{
    public ConfirmOrderPaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.PaidAmount)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .PrecisionScale(18, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");
    }
}
