using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Views;

public class BlockCategoryView
{
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = default!;
    public string CategoryDisplayName { get; init; } = default!;
    public Guid BlockId { get; init; }
    public string BlockName { get; init; } = default!;
    public string TypeId { get; init; } = default!;
    public string SubTypeId { get; init; } = default!;
    public CubeSize CubeSize { get; init; }
    public int PCU { get; init; }
}
