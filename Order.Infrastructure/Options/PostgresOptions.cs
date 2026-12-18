using System.ComponentModel.DataAnnotations;

namespace Order.Infrastructure.Options;

public class PostgresOptions
{
    // Host=...;Port=...;Database=...;Username=...;Password=...
    [Required]
    public string ConnectionString { get; set; } = default!;
}
