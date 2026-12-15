using FluentValidation;

namespace Catalog.API.Features.Categories.Create;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(" {PropertyName} is required. Can't be empty")
            .Length(4, 25).WithMessage("{PropertyName} name must be between {MinLength} and {MaxLength} characters");
    }
}
