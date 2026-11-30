using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Entities.Blueprints;
using SpaceEngineers.Data.Shared;
using System.Collections;
using System.Diagnostics;

namespace SpaceEngineers.Data.Collections;

[DebuggerDisplay("Count = {Count}")]
public class CubeBlockCollection(IEnumerable<CubeBlock> blocks) : IReadOnlyCollection<CubeBlock>
{
    private const string OBJECT_BUILDER_PREFIX = "MyObjectBuilder_";
    private readonly List<CubeBlock> blocks = blocks.ToList();
    private Dictionary<(CubeSize, string, string), CubeBlock>? lookup;
    public int Count { get => blocks.Count; }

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

    public IEnumerable<ProductionCubeBlock> GetProductionCubeBlocks()
    {
        return blocks.OfType<ProductionCubeBlock>().ToList();
    }

    public IEnumerable<PhysicalItemListItem> GetComponents()
    {
        var comp = blocks.SelectMany(b => b.Components)
            .GroupBy(pi => pi.Component)
            .Select(g => new PhysicalItemListItem() { Component = g.Key, Quantity = g.Sum(p => p.Quantity) })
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

        lookup ??= BuildLookup();
        if (lookup.TryGetValue((size, block.TypeId, block.SubTypeId), out var exact))
            return exact;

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