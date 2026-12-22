using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Order.Application.Contracts.Persistence;
using Order.Domain.Common;

namespace Order.Infrastructure.Persistence.Repositories;

// the EF Core version of IGenericRepository: every method only changes what EF Core tracks, nothing is written to the database
// until IUnitOfWork saves. DbContext is scoped (one per request), so the repository is scoped too
public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : BaseEntity
{
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.Set<T>().FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken)
    {
        await context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public void Update(T entity)
    {
        // an entity that was loaded through this context is tracked: EF already knows what changed, and Update would
        // mark everything of it (and of its lines) as changed. Only an entity that EF doesn't know needs it
        if (context.Entry(entity).State == EntityState.Detached)
        {
            context.Set<T>().Update(entity);
        }
    }

    public void Remove(T entity)
    {
        context.Set<T>().Remove(entity);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
    {
        return await context.Set<T>().AnyAsync(predicate, cancellationToken);
    }
}
