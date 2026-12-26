using System.ComponentModel.DataAnnotations;

namespace MicroService.Bus.Options;

public class BusOptions
{
    [Required]
    public required string Address { get; set; }

    [Required]
    public required string UserName { get; set; }

    [Required]
    public required string Password { get; set; }

    [Range(1, 65535)]
    public required ushort Port { get; set; }
}
