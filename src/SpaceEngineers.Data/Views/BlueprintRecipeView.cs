namespace SpaceEngineers.Data.Views;

public class BlueprintRecipeView
{
    public Guid BlueprintId { get; init; }
    public string BlueprintName { get; init; } = default!;
    public string BlueprintSubTypeId { get; init; } = default!;
    public decimal BaseProductionTimeInSeconds { get; init; }
    public string Direction { get; init; } = default!;
    public Guid ItemId { get; init; }
    public string ItemName { get; init; } = default!;
    public string ItemTypeId { get; init; } = default!;
    public decimal Quantity { get; init; }
}
