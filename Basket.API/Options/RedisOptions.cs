using System.ComponentModel.DataAnnotations;

namespace Basket.API.Options;

public class RedisOptions
{
    [Required]
    public string ConnectionString { get; set; } = default!;

    // prefix of every key written by this service: "basket:..."
    [Required]
    public string InstanceName { get; set; } = default!;
}
