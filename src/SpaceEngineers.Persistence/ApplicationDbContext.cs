using Microsoft.EntityFrameworkCore;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Data.Entities;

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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}