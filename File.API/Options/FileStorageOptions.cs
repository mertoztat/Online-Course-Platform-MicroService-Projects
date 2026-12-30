using System.ComponentModel.DataAnnotations;

namespace File.API.Options;

public class FileStorageOptions
{
    [Required]
    [Url]
    public required string PublicBaseUrl { get; set; }
}
