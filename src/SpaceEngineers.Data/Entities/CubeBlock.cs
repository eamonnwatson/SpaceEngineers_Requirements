using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Entities;

public class CubeBlock : BaseItem
{
    private readonly List<PhysicalItemListItem> components = [];
    private readonly List<BlockCategory> categories = [];
    public bool Public { get; private init; }
    public bool IsAirTight { get; private init; }
    public CubeSize CubeSize { get; private init; }
    public decimal BuildTimeSeconds { get; private init; }
    public int PCU { get; private init; }
    public IReadOnlyList<PhysicalItemListItem> Components { get => components; }
    public PhysicalItemListItem? CriticalComponent { get => components.FirstOrDefault(c => c.IsCritical); }
    public IReadOnlyList<BlockCategory> Categories { get => categories; }
    protected CubeBlock(Guid id, string typeId, string subTypeId, string displayName, string fileName,
                      bool @public, CubeSize cubeSize, decimal buildTimeSeconds, int pCU, bool isAirTight)
        : base(id, typeId, subTypeId, displayName, fileName)
    {
        Public = @public;
        IsAirTight = isAirTight;
        CubeSize = cubeSize;
        BuildTimeSeconds = buildTimeSeconds;
        PCU = pCU;
    }

    public void AddComponent(int quantity, PhysicalItem item, bool criticalComponent = false)
    {
        components.Add(PhysicalItemListItem.Create(quantity, item, criticalComponent));
    }

    public void AddCategory(BlockCategory category)
    {
        if (!categories.Contains(category))
            categories.Add(category);
    }

    public static CubeBlock Create(string typeId, string subTypeId, string displayName, string fileName,
                                   bool @public, CubeSize cubeSize, decimal buildTimeSeconds, int pCU, bool isAirTight = false)
    {
        return new CubeBlock(Guid.NewGuid(), typeId, subTypeId, displayName, fileName, @public, cubeSize,
                             buildTimeSeconds, pCU, isAirTight);
    }

}