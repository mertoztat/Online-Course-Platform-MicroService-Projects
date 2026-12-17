using FluentValidation;
using File.API.Constants;

namespace File.API.Features.Files.Upload;

public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator()
    {
        RuleFor(x => x.File)
            .NotNull().WithMessage("A file is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.File.Length)
                    .Cascade(CascadeMode.Stop)
                    .GreaterThan(0).WithMessage("The file can't be empty")
                    .LessThanOrEqualTo(FileConst.MaxFileSizeInBytes)
                    .WithMessage($"The file can't be bigger than {FileConst.MaxFileSizeInBytes / 1024 / 1024} MB");

                RuleFor(x => Path.GetExtension(x.File.FileName).ToLowerInvariant())
                    .Must(extension => FileConst.AllowedExtensions.Contains(extension))
                    .WithMessage($"Only these file types are allowed: {string.Join(", ", FileConst.AllowedExtensions)}");

                RuleFor(x => x.File.ContentType.ToLowerInvariant())
                    .Must(contentType => FileConst.AllowedContentTypes.Contains(contentType))
                    .WithMessage($"Only these content types are allowed: {string.Join(", ", FileConst.AllowedContentTypes)}");
            });
    }
}
