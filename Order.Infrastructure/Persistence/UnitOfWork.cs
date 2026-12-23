using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Order.Application.Contracts.Persistence;

namespace Order.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork, IDisposable, IAsyncDisposable
{
    private IDbContextTransaction? _transaction;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            context.ChangeTracker.Clear();

            throw new ConcurrencyException("The data was changed by someone else, read it again and retry", exception);
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken)
    {
        if (_transaction is not null)
        {
            throw new InvalidOperationException("A transaction is already open, nested transactions are not supported");
        }

        _transaction = await context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = OpenTransaction("commit");

        // Commit only closes the transaction, it doesn't write what EF Core still holds in memory: that would be lost without a word
        if (context.ChangeTracker.HasChanges())
        {
            throw new InvalidOperationException("There are changes that are not saved, call SaveChangesAsync before the commit");
        }

        try
        {
            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await CloseTransactionAsync();
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = OpenTransaction("rollback");

        try
        {
            await transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await CloseTransactionAsync();
        }
    }


    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    public async ValueTask DisposeAsync()
    {
        await CloseTransactionAsync();
    }

    private IDbContextTransaction OpenTransaction(string operation)
    {
        return _transaction ?? throw new InvalidOperationException($"There is no open transaction to {operation}");
    }

    private async Task CloseTransactionAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
