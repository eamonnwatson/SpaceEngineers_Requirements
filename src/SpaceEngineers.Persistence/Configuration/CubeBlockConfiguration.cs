using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Persistence.Configuration;

internal class CubeBlockConfiguration : IEntityTypeConfiguration<CubeBlock>
{
    public void Configure(EntityTypeBuilder<CubeBlock> builder)
    {
        builder.HasMany(e => e.Components).WithOne().HasForeignKey("CubeBlockId");
        builder.Navigation(e => e.Components).AutoInclude();
        builder.HasMany(e => e.Categories)
               .WithMany()
               .UsingEntity("CubeBlockCategories",
                   r => r.HasOne(typeof(BlockCategory)).WithMany().HasForeignKey("BlockCategoryId"),
                   l => l.HasOne(typeof(CubeBlock)).WithMany().HasForeignKey("CubeBlockId"));
        builder.Navigation(e => e.Categories).AutoInclude();
        builder.Ignore(e => e.CriticalComponent);
        builder.HasIndex(e => new { e.TypeId, e.SubTypeId });
    }
}