using FluentValidation;

namespace Catalog.API.Features.Categories.Update;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("{PropertyName} is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Length(4, 25).WithMessage("{PropertyName} must be between {MinLength} and {MaxLength} characters");
    }
}
