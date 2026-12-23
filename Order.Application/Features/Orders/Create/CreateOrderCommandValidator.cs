using FluentValidation;
using Order.Domain.ValueObjects;

namespace Order.Application.Features.Orders.Create;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.BuyerId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.Address)
            .NotNull().WithMessage("{PropertyName} is required");

        When(x => x.Address is not null, () =>
        {
            RuleFor(x => x.Address.Line).Cascade(CascadeMode.Stop).Required(Address.LineMaxLength);
            RuleFor(x => x.Address.District).Cascade(CascadeMode.Stop).Required(Address.DistrictMaxLength);
            RuleFor(x => x.Address.City).Cascade(CascadeMode.Stop).Required(Address.CityMaxLength);
            RuleFor(x => x.Address.ZipCode).Cascade(CascadeMode.Stop).Required(Address.ZipCodeMaxLength);
        });
    }
}

internal static class AddressRuleExtensions
{
    // the domain trims the fields before it checks them, so the length is checked on the trimmed text
    public static IRuleBuilderOptions<T, string> Required<T>(this IRuleBuilder<T, string> rule, int maxLength)
    {
        return rule
            .NotEmpty().WithMessage("{PropertyName} is required")
            .Must(value => value.Trim().Length <= maxLength)
            .WithMessage($"{{PropertyName}} can't be longer than {maxLength} characters");
    }
}
