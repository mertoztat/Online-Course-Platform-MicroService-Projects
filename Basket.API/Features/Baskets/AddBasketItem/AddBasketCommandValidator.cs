using FluentValidation;

namespace Basket.API.Features.Baskets.AddBasketItem;

public class AddBasketCommandValidator : AbstractValidator<AddBasketCommand>
{
    public AddBasketCommandValidator()
    {
        RuleFor(x => x.CourseId)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.CourseName)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Length(4, 100).WithMessage("{PropertyName} must be between {MinLength} and {MaxLength} characters");

        RuleFor(x => x.CoursePrice)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .PrecisionScale(18, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");

        RuleFor(x => x.ImageUrl)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .MaximumLength(2048).WithMessage("{PropertyName} can't be longer than {MaxLength} characters")
            .Must(BeAValidHttpUrl).WithMessage("{PropertyName} must be a valid http or https url");
    }

    private static bool BeAValidHttpUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
