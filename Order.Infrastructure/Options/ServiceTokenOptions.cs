using System.ComponentModel.DataAnnotations;

namespace Order.Infrastructure.Options;

public class ServiceTokenOptions
{
    [Required]
    [Url]
    public required string TokenUrl { get; set; }

    [Required]
    public required string ClientId { get; set; }

    [Required]
    public required string ClientSecret { get; set; }
}
