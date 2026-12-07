using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Shared;

namespace SpaceEngineersRequirements.Interactive;

/// <summary>A cube block type and quantity in a <see cref="Recipe"/>, identified by cube size, type id and subtype id.</summary>
internal sealed class RecipeItem
{
    public string TypeId { get; set; } = string.Empty;
    public string SubTypeId { get; set; } = string.Empty;
    public CubeSize CubeSize { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public bool Matches(CubeBlock block)
        => block.CubeSize == CubeSize && block.TypeId == TypeId && block.SubTypeId == SubTypeId;
}

/// <summary>A user-defined list of blocks and quantities, persisted as JSON by <see cref="RecipeStore"/>.</summary>
internal sealed class Recipe
{
    public string Name { get; set; } = "New Recipe";
    public AssemblerEfficiency AssemblerEfficiency { get; set; } = AssemblerEfficiency.x3;
    public List<RecipeItem> Items { get; set; } = [];

    public int TotalBlocks => Items.Sum(i => i.Quantity);

    /// <summary>Adds a block, increasing the quantity if it is already present. Non-positive quantities are ignored.</summary>
    public void Add(CubeBlock block, int quantity)
    {
        if (quantity <= 0)
            return;

        var existing = Items.FirstOrDefault(i => i.Matches(block));
        if (existing is not null)
        {
            existing.Quantity += quantity;
            return;
        }

        Items.Add(new RecipeItem
        {
            TypeId = block.TypeId,
            SubTypeId = block.SubTypeId,
            CubeSize = block.CubeSize,
            DisplayName = block.DisplayName,
            Quantity = quantity
        });
    }

    /// <summary>Sets an item's quantity; a quantity of zero or less removes the item.</summary>
    public void SetQuantity(RecipeItem item, int quantity)
    {
        if (quantity <= 0)
            Items.Remove(item);
        else
            item.Quantity = quantity;
    }

    public void Remove(RecipeItem item) => Items.Remove(item);

    /// <summary>Matches items to block definitions; items with no definition (e.g. after a game update) are reported as missing.</summary>
    public RecipeResolution Resolve(CubeBlockCollection allBlocks)
    {
        var resolved = new List<(CubeBlock Block, int Quantity)>();
        var missing = new List<RecipeItem>();

        foreach (var item in Items)
        {
            var block = allBlocks.FirstOrDefault(item.Matches);
            if (block is null)
                missing.Add(item);
            else
                resolved.Add((block, item.Quantity));
        }

        return new RecipeResolution(resolved, missing);
    }
}

internal sealed record RecipeResolution(IReadOnlyList<(CubeBlock Block, int Quantity)> Blocks, IReadOnlyList<RecipeItem> Missing);
