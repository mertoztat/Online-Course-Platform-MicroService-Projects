using System.ComponentModel.DataAnnotations;

namespace Basket.API.Options;

public class RedisOptions
{
    [Required]
    public string ConnectionString { get; set; } = default!;
}
