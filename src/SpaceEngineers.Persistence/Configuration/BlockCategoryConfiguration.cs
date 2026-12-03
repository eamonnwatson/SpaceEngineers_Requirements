using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Persistence.Configuration;

internal class BlockCategoryConfiguration : IEntityTypeConfiguration<BlockCategory>
{
    public void Configure(EntityTypeBuilder<BlockCategory> builder)
    {
        builder.HasIndex(e => e.Name).IsUnique();
    }
}
