using System.Text.RegularExpressions;
using FluentValidation;

namespace File.API.Features.Files.Delete;

public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
{
    // only the names this service generates: letters, digits and "-" followed by an allowed image extension.
    // There is no "/" or ".." in it, so the name can't point to another folder
    private static readonly Regex FileNamePattern =
        new(@"^[A-Za-z0-9-]{1,64}\.(jpg|jpeg|png|webp)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public DeleteFileCommandValidator()
    {
        RuleFor(x => x.FileName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} is required. Can't be empty")
            .Must(fileName => FileNamePattern.IsMatch(fileName)).WithMessage("{PropertyName} is not valid");
    }
}
