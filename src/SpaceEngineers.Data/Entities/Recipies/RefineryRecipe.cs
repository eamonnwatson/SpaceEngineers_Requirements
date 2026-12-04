namespace SpaceEngineers.Data.Entities.Recipies;

public class RefineryRecipe(ProductionCubeBlock refinery)
{
    public ProductionCubeBlock Refinery { get; } = refinery;
    public IReadOnlyCollection<PhysicalItemListItem> Ores { get; internal set; } = default!;
    public PhysicalItemListItem? Stone { get; internal set; }
    public IReadOnlyCollection<PhysicalItemListItem> OresWithYieldModules { get; internal set; } = [];
    public PhysicalItemListItem? StoneWithYieldModules { get; internal set; }
    public bool Distinct { get; internal set; }
}