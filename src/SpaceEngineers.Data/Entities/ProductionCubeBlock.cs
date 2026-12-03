using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Entities;

public class ProductionCubeBlock : CubeBlock
{
    private readonly List<Blueprint> blueprints = [];
    public decimal RefineSpeed { get; private init; }
    public decimal MaterialEfficiency { get; private init; }
    public IReadOnlyList<Blueprint> Blueprints { get => blueprints; }

    private ProductionCubeBlock(Guid id, string typeId, string subTypeId, string displayName, string fileName,
                      bool @public, CubeSize cubeSize, decimal buildTimeSeconds, int pCU, decimal refineSpeed, decimal materialEfficiency, bool isAirTight)
        : base(id, typeId, subTypeId, displayName, fileName, @public, cubeSize, buildTimeSeconds, pCU, isAirTight)
    {
        RefineSpeed = refineSpeed;
        MaterialEfficiency = materialEfficiency;
    }

    public void AddBlueprint(Blueprint item)
    {
        blueprints.Add(item);
    }

    public static ProductionCubeBlock Create(string typeId, string subTypeId, string displayName, string fileName,
                               bool @public, CubeSize cubeSize, decimal buildTimeSeconds, int pCU, decimal refineSpeed, decimal materialEfficiency, bool isAirTight = false)
    {
        return new ProductionCubeBlock(Guid.NewGuid(), typeId, subTypeId, displayName, fileName, @public, cubeSize,
                             buildTimeSeconds, pCU, refineSpeed, materialEfficiency, isAirTight);
    }

    public bool CanCreateComponent(PhysicalItem component)
    {
        return blueprints.Any(bp => bp.Results.Any(r => r.Component == component));
    }

    // Assume there should only ever be one blueprint to craft a single component...
    public Blueprint? GetBlueprintToCraftComponent(PhysicalItem component)
    {
        return blueprints.FirstOrDefault(bp => bp.Results.Any(r => r.Component == component));
    }

    public IEnumerable<Blueprint> GetBlueprintsToCraftIngots(PhysicalItem ingot)
    {
        return blueprints.Where(bp => bp.Results.Any(r => r.Component == ingot));
    }
}