using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Entities.Blueprints;
using SpaceEngineers.Data.Shared;
using System.Collections;
using System.Diagnostics;

namespace SpaceEngineers.Data.Collections;

/// <summary>
/// A read-only set of <see cref="CubeBlock"/> definitions with helpers to match blueprint blocks and aggregate components.
/// </summary>
[DebuggerDisplay("Count = {Count}")]
public class CubeBlockCollection(IEnumerable<CubeBlock> blocks) : IReadOnlyCollection<CubeBlock>
{
    private const string OBJECT_BUILDER_PREFIX = "MyObjectBuilder_";
    private readonly List<CubeBlock> blocks = blocks.ToList();
    private Dictionary<(CubeSize, string, string), CubeBlock>? lookup;
    public int Count { get => blocks.Count; }

    /// <summary>
    /// Matches blueprint blocks against this collection by cube size, type id and subtype id.
    /// </summary>
    /// <returns>The matched definitions (one per input block, so duplicates are kept) and the blocks with no match.</returns>
    public BlueprintCubeBlockResult FindBlueprintCubeBlocks(IEnumerable<BlueprintCubeBlock> blocks)
    {
        List<BlueprintCubeBlock> notFound = [];
        List<CubeBlock> found = [];

        foreach (var block in blocks)
        {
            var cubeBlock = GetCubeBlock(block);
            if (cubeBlock is null)
                notFound.Add(block);
            else
                found.Add(cubeBlock);
        }

        return new BlueprintCubeBlockResult(new CubeBlockCollection(found), notFound);
    }

    /// <summary>Returns the assemblers and refineries in this collection.</summary>
    public IEnumerable<ProductionCubeBlock> GetProductionCubeBlocks()
    {
        return blocks.OfType<ProductionCubeBlock>().ToList();
    }

    /// <summary>Sums the components needed to build every block, ordered by descending quantity.</summary>
    public IEnumerable<PhysicalItemListItem> GetComponents()
    {
        var comp = blocks.SelectMany(b => b.Components)
            .GroupBy(pi => pi.Component)
            .Select(g => PhysicalItemListItem.Create(g.Sum(p => p.Quantity), g.Key))
            .OrderByDescending(p => p.Quantity)
            .ToList();

        return comp;
    }

    public IEnumerator<CubeBlock> GetEnumerator()
    {
        return blocks.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return blocks.GetEnumerator();
    }
    private CubeBlock? GetCubeBlock(BlueprintCubeBlock block)
    {
        if (!Enum.TryParse<CubeSize>(block.CubeSize, true, out var size))
            return null;

        // Built lazily on first use; the first definition wins when duplicates share a key.
        lookup ??= BuildLookup();
        if (lookup.TryGetValue((size, block.TypeId, block.SubTypeId), out var exact))
            return exact;

        // Blueprint files prefix type ids with "MyObjectBuilder_" while game definitions may not.
        var typeId = block.TypeId.Replace(OBJECT_BUILDER_PREFIX, "");

        return lookup.GetValueOrDefault((size, typeId, block.SubTypeId));
    }

    private Dictionary<(CubeSize, string, string), CubeBlock> BuildLookup()
    {
        var result = new Dictionary<(CubeSize, string, string), CubeBlock>();
        foreach (var cb in blocks)
            result.TryAdd((cb.CubeSize, cb.TypeId, cb.SubTypeId), cb);
        return result;
    }
}