using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Views;

public class BlockTotalsView
{
    public Guid BlockId { get; init; }
    public string BlockName { get; init; } = default!;
    public string SubTypeId { get; init; } = default!;
    public CubeSize CubeSize { get; init; }
    public int PCU { get; init; }
    public decimal BuildTimeSeconds { get; init; }
    public int DistinctComponents { get; init; }
    public double TotalComponentCount { get; init; }
    public double TotalMass { get; init; }
    public double TotalVolume { get; init; }
}
