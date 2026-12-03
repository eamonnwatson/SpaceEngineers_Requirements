using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Persistence.Configuration;

internal class BlueprintConfiguration : IEntityTypeConfiguration<Blueprint>
{
    public void Configure(EntityTypeBuilder<Blueprint> builder)
    {
        builder.HasMany(e => e.Prerequisites).WithOne().HasForeignKey("PrerequisiteBlueprintId");
        builder.HasMany(e => e.Results).WithOne().HasForeignKey("ResultBlueprintId");
        builder.Navigation(e => e.Prerequisites).AutoInclude();
        builder.Navigation(e => e.Results).AutoInclude();
        builder.HasIndex(e => new { e.TypeId, e.SubTypeId });
    }
}