using FluentValidation;

namespace Catalog.API.Features.Courses.Update;

public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("{PropertyName} is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Length(4, 100).WithMessage("{PropertyName} must be between {MinLength} and {MaxLength} characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .MaximumLength(1000).WithMessage("{PropertyName} can't be longer than {MaxLength} characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .PrecisionScale(18, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");

        // optional, but if it is sent it must be a valid http/https url
        RuleFor(x => x.ImageUrl)
            .MaximumLength(2048).WithMessage("{PropertyName} can't be longer than {MaxLength} characters")
            .Must(BeAValidHttpUrl).WithMessage("{PropertyName} must be a valid http or https url")
            .When(x => x.ImageUrl is not null);

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("{PropertyName} is required");
    }

    private static bool BeAValidHttpUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
