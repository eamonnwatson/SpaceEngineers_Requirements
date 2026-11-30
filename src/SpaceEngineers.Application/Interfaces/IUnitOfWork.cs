using FluentResults;

namespace SpaceEngineers.Application.Interfaces;

public interface IUnitOfWork
{
    Task PrepareDatabase();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<Result> ExecuteInTransactionAsync(Func<CancellationToken, Task<Result>> work, CancellationToken cancellationToken = default);
}