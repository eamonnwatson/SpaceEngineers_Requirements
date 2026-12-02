namespace SpaceEngineers.Data.Views;

public class ItemUsageView
{
    public Guid ItemId { get; init; }
    public string ItemName { get; init; } = default!;
    public string TypeId { get; init; } = default!;
    public string SubTypeId { get; init; } = default!;
    public int UsedInBlocks { get; init; }
    public int UsedAsInputInBlueprints { get; init; }
    public int ProducedByBlueprints { get; init; }
}
