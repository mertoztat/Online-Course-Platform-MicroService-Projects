using FluentValidation;

namespace Basket.API.Features.Baskets.AddBasketItem;

public class AddBasketCommandValidator : AbstractValidator<AddBasketCommand>
{
    public AddBasketCommandValidator()
    {
        RuleFor(x => x.CourseId)
            .NotEmpty().WithMessage("{PropertyName} is required");
    }
}
