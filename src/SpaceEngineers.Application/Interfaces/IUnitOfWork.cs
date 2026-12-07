using FluentResults;

namespace SpaceEngineers.Application.Interfaces;

/// <summary>Controls database creation and transactional persistence.</summary>
public interface IUnitOfWork
{
    /// <summary>Deletes any existing database and creates a fresh one.</summary>
    Task PrepareDatabase();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    /// <summary>Runs <paramref name="work"/> in a transaction, committing only when it returns a successful result.</summary>
    Task<Result> ExecuteInTransactionAsync(Func<CancellationToken, Task<Result>> work, CancellationToken cancellationToken = default);
}