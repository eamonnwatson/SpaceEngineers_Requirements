using FluentResults;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Application.Interfaces;

/// <summary>Reads and stages game data. Saves are only persisted when <see cref="UnitOfWork"/> commits.</summary>
public interface IRepository
{
    /// <summary>The unit of work used to commit staged changes.</summary>
    IUnitOfWork UnitOfWork { get; }
    Task<Result> SaveBlueprints(IEnumerable<Blueprint> blueprints);
    Task<Result> SavePhysicalItems(IEnumerable<PhysicalItem> physicalItems);
    Task<Result> SaveCubeBlocks(IEnumerable<CubeBlock> cubeBlocks);
    Task<Result<IReadOnlyCollection<Blueprint>>> GetBlueprints();
    Task<Result<IReadOnlyCollection<PhysicalItem>>> GetPhysicalItems();
    Task<Result<IReadOnlyCollection<CubeBlock>>> GetCubeBlocks();
}