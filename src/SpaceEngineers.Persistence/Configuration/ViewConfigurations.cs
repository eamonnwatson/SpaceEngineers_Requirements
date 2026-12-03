using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceEngineers.Data.Views;

namespace SpaceEngineers.Persistence.Configuration;

internal class BlockComponentViewConfiguration : IEntityTypeConfiguration<BlockComponentView>
{
    public void Configure(EntityTypeBuilder<BlockComponentView> builder) => builder.HasNoKey().ToView("vw_BlockComponents");
}

internal class BlueprintRecipeViewConfiguration : IEntityTypeConfiguration<BlueprintRecipeView>
{
    public void Configure(EntityTypeBuilder<BlueprintRecipeView> builder) => builder.HasNoKey().ToView("vw_BlueprintRecipes");
}

internal class ProducerBlueprintViewConfiguration : IEntityTypeConfiguration<ProducerBlueprintView>
{
    public void Configure(EntityTypeBuilder<ProducerBlueprintView> builder) => builder.HasNoKey().ToView("vw_ProducerBlueprints");
}

internal class BlockTotalsViewConfiguration : IEntityTypeConfiguration<BlockTotalsView>
{
    public void Configure(EntityTypeBuilder<BlockTotalsView> builder) => builder.HasNoKey().ToView("vw_BlockTotals");
}

internal class ComponentToIngotViewConfiguration : IEntityTypeConfiguration<ComponentToIngotView>
{
    public void Configure(EntityTypeBuilder<ComponentToIngotView> builder) => builder.HasNoKey().ToView("vw_ComponentToIngot");
}

internal class BlockCategoryViewConfiguration : IEntityTypeConfiguration<BlockCategoryView>
{
    public void Configure(EntityTypeBuilder<BlockCategoryView> builder) => builder.HasNoKey().ToView("vw_BlockCategories");
}

internal class ItemUsageViewConfiguration : IEntityTypeConfiguration<ItemUsageView>
{
    public void Configure(EntityTypeBuilder<ItemUsageView> builder) => builder.HasNoKey().ToView("vw_ItemUsage");
}
