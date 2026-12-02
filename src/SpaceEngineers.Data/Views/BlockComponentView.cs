using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Views;

public class BlockComponentView
{
    public Guid BlockId { get; init; }
    public string BlockName { get; init; } = default!;
    public string BlockSubTypeId { get; init; } = default!;
    public CubeSize CubeSize { get; init; }
    public Guid ComponentId { get; init; }
    public string ComponentName { get; init; } = default!;
    public decimal Quantity { get; init; }
    public bool IsCritical { get; init; }
}
