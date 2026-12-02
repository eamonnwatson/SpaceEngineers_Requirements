namespace SpaceEngineers.Data.Views;

public class ComponentToIngotView
{
    public Guid ComponentId { get; init; }
    public string ComponentName { get; init; } = default!;
    public string ComponentTypeId { get; init; } = default!;
    public Guid BlueprintId { get; init; }
    public string BlueprintName { get; init; } = default!;
    public double OutputQuantity { get; init; }
    public Guid IngredientId { get; init; }
    public string IngredientName { get; init; } = default!;
    public string IngredientTypeId { get; init; } = default!;
    public double IngredientQuantity { get; init; }
    public double IngredientPerUnit { get; init; }
}
