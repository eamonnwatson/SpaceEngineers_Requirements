using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Persistence.Configuration;

internal class ProductionCubeBlockConfiguration : IEntityTypeConfiguration<ProductionCubeBlock>
{
    public void Configure(EntityTypeBuilder<ProductionCubeBlock> builder)
    {
        builder.HasMany(e => e.Blueprints)
               .WithMany(e => e.ProductionCubeBlocks)
               .UsingEntity("ProductionCubeBlockBlueprints",
                   r => r.HasOne(typeof(Blueprint)).WithMany().HasForeignKey("BlueprintId"),
                   l => l.HasOne(typeof(ProductionCubeBlock)).WithMany().HasForeignKey("ProductionCubeBlockId"));
        builder.Navigation(e => e.Blueprints).AutoInclude();
    }
}