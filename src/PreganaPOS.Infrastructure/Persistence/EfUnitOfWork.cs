using Microsoft.EntityFrameworkCore;
using PreganaPOS.Application.Abstractions;

namespace PreganaPOS.Infrastructure.Persistence;

/// <summary>
///   Represents the Entity Framework implementation of the Unit of Work pattern for managing database transactions.
/// </summary>
/// <param name="db"></param>
public sealed class EfUnitOfWork(PreganaPosDbContext db) : IUnitOfWork
{
    public void Execute(Action operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        using var transaction = db.Database.BeginTransaction();
        operation();
        transaction.Commit();
    }

    public async Task ExecuteAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await operation(cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
