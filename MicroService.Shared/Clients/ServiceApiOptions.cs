using System.ComponentModel.DataAnnotations;

namespace MicroService.Shared.Clients;

public abstract class ServiceApiOptions
{
    [Required]
    [Url]
    public string BaseUrl { get; set; } = default!;
}
