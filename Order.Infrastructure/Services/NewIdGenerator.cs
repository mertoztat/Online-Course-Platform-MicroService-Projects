using MassTransit;
using Order.Application.Contracts;

namespace Order.Infrastructure.Services;

// the same way the other services (Catalog, Discount) create their ids.
// When the service moves to .NET 9 this class can use Guid.CreateVersion7() and nothing else changes
public class NewIdGenerator : IIdGenerator
{
    public Guid New()
    {
        return NewId.NextSequentialGuid();
    }
}
