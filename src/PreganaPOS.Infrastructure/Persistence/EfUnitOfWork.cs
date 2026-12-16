
using PreganaPOS.Application.Abstractions;

namespace PreganaPOS.Infrastructure.Persistence;

/// <summary>
///   Represents the Entity Framework implementation of the Unit of Work pattern for managing database transactions.
/// </summary>
/// <param name="db"></param>
public sealed class EfUnitOfWork(PreganaPosDbContext db) : IUnitOfWork
{

    #region Methodes non Asynchrone

    //commentaire : This class implements the IUnitOfWork interface and provides methods to execute operations
    //within a database transaction using Entity Framework.
    public void Execute(Action operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        using var transaction = db.Database.BeginTransaction();
        operation();
        transaction.Commit();
    }

    #endregion

    #region Methodes Asynchrones


    /// <summary>/// Executes an asynchronous operation within a database transaction.
    /// </summary>
    public async Task ExecuteAsync(
    Func<CancellationToken, Task> operation,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await operation(cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
    #endregion
}
