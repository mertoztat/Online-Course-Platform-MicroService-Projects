using FluentValidation;

namespace Catalog.API.Features.Courses.Create;

public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    private const long MaxPictureSizeInBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedPictureExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Length(4, 100).WithMessage("{PropertyName} must be between {MinLength} and {MaxLength} characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .MaximumLength(1000).WithMessage("{PropertyName} can't be longer than {MaxLength} characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0")
            .PrecisionScale(18, 2, false).WithMessage("{PropertyName} can have at most 2 decimal places");

        When(x => x.Picture is not null, () =>
        {
            RuleFor(x => x.Picture!.Length)
                .InclusiveBetween(1, MaxPictureSizeInBytes)
                .WithMessage("Picture must not be empty or bigger than 5 MB")
                .OverridePropertyName("Picture");

            RuleFor(x => Path.GetExtension(x.Picture!.FileName).ToLowerInvariant())
                .Must(extension => AllowedPictureExtensions.Contains(extension))
                .WithMessage("Picture must be a jpg, jpeg, png or webp file")
                .OverridePropertyName("Picture");
        });

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("{PropertyName} is required");
    }
}
