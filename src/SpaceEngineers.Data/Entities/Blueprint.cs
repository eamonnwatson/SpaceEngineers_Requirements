namespace SpaceEngineers.Data.Entities;

public class Blueprint : BaseItem
{
    private readonly List<PhysicalItemListItem> prerequisites = [];
    private readonly List<PhysicalItemListItem> results = [];
    private readonly List<ProductionCubeBlock> productionCubeBlocks = [];
    public decimal BaseProductionTimeInSeconds { get; private init; }
    public IReadOnlyList<PhysicalItemListItem> Prerequisites { get => prerequisites; }
    public IReadOnlyList<PhysicalItemListItem> Results { get => results; }
    public IReadOnlyList<ProductionCubeBlock> ProductionCubeBlocks { get => productionCubeBlocks; }
    private Blueprint(Guid id, string typeId, string subTypeId, string displayName, string fileName,
                      decimal baseProductionTimeInSeconds)
        : base(id, typeId, subTypeId, displayName, fileName)
    {
        BaseProductionTimeInSeconds = baseProductionTimeInSeconds;
    }
    public void AddPrerequisite(decimal quantity, PhysicalItem item)
    {
        prerequisites.Add(PhysicalItemListItem.Create(quantity, item));
    }
    public void AddResult(decimal quantity, PhysicalItem item)
    {
        results.Add(PhysicalItemListItem.Create(quantity, item));
    }

    public static Blueprint Create(string typeId, string subTypeId, string displayName, string fileName,
                                   decimal baseProductionTimeInSeconds)
    {
        return new Blueprint(Guid.NewGuid(), typeId, subTypeId, displayName, fileName, baseProductionTimeInSeconds);
    }

}