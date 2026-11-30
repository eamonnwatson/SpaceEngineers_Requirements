using FluentResults;
using Microsoft.EntityFrameworkCore;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Data.Entities;
using System.Data.Common;

namespace SpaceEngineers.Persistence;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options), IUnitOfWork
{
    public required DbSet<PhysicalItem> PhysicalItems { get; init; }
    public required DbSet<Blueprint> Blueprints { get; init; }
    public required DbSet<CubeBlock> CubeBlocks { get; init; }
    public required DbSet<ProductionCubeBlock> ProductionCubeBlocks { get; init; }

    public async Task PrepareDatabase()
    {
        await Database.EnsureDeletedAsync();
        await Database.EnsureCreatedAsync();
    }

    public async Task<Result> ExecuteInTransactionAsync(Func<CancellationToken, Task<Result>> work, CancellationToken cancellationToken = default)
    {
        await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await work(cancellationToken);
            if (result.IsFailed)
            {
                await transaction.RollbackAsync(cancellationToken);
                ChangeTracker.Clear();
                return result;
            }

            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (Exception ex) when (ex is DbException or DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);
            ChangeTracker.Clear();
            return Result.Fail(new Error("Database Failure").CausedBy(ex));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}