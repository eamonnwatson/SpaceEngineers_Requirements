using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Views;

public class ProducerBlueprintView
{
    public Guid ProducerId { get; init; }
    public string ProducerName { get; init; } = default!;
    public CubeSize CubeSize { get; init; }
    public decimal RefineSpeed { get; init; }
    public decimal MaterialEfficiency { get; init; }
    public Guid BlueprintId { get; init; }
    public string BlueprintName { get; init; } = default!;
    public decimal BaseProductionTimeInSeconds { get; init; }
    public Guid OutputItemId { get; init; }
    public string OutputItemName { get; init; } = default!;
    public decimal OutputQuantity { get; init; }
}
