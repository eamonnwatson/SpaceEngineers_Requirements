using SpaceEngineers.Data.Entities.Blueprints;
using SpaceEngineers.Data.Shared;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;
using Entities = SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Parser.Mapper;

internal class SbcMapper : ISbcMapper
{
    public IEnumerable<Entities.PhysicalItem> MapAmmoMagazines(IEnumerable<AmmoMagazine> ammoMagazines)
    {
        return ammoMagazines
            .Select(a =>
                Data.Entities.PhysicalItem.Create(
                    a.TypeId,
                    a.SubtypeId,
                    a.DisplayName,
                    a.FileName,
                    a.Mass,
                    a.Volume,
                    a.CanPlayerOrder))
                .ToList();
    }

    public IEnumerable<BlueprintCubeBlock> MapBlueprintCubeBlocks(IEnumerable<CubeGrid> cubeGrids)
    {
        return cubeGrids.SelectMany(i => i.Prerequisites.Select(p => new BlueprintCubeBlock(i.GridSizeEnum, p.Type, p.SubtypeName))).ToList();
    }

    public IEnumerable<Entities.Blueprint> MapBlueprints(IEnumerable<Blueprint> blueprints, IEnumerable<Entities.PhysicalItem> physicalItems)
    {
        var itemLookup = BuildItemLookup(physicalItems);

        return blueprints
            .Select(b =>
            {
                var bp = Data.Entities.Blueprint.Create(
                    b.TypeId,
                    b.SubtypeId,
                    b.DisplayName,
                    b.FileName,
                    b.BaseProductionTimeInSeconds);

                foreach (var item in b.Prerequisites)
                {
                    var pre = GetItem(item);
                    if (pre is not null)
                        bp.AddPrerequisite(item.Amount, pre);
                }

                foreach (var item in b.Results)
                {
                    var res = GetItem(item);
                    if (res is not null)
                        bp.AddResult(item.Amount, res);
                }

                if (b.Result is not null)
                {
                    var res = GetItem(b.Result);
                    if (res is not null)
                        bp.AddResult(b.Result.Amount, res);
                }

                return bp;
            })
            .ToList();

        Entities.PhysicalItem? GetItem(Models.BlueprintItem item)
            => itemLookup.GetValueOrDefault((item.TypeId, item.SubtypeId));

    }

    private static Dictionary<(string TypeId, string SubTypeId), Entities.PhysicalItem> BuildItemLookup(IEnumerable<Entities.PhysicalItem> physicalItems)
    {
        var lookup = new Dictionary<(string, string), Entities.PhysicalItem>();
        foreach (var item in physicalItems)
            lookup.TryAdd((item.TypeId, item.SubTypeId), item);
        return lookup;
    }

    public IEnumerable<Entities.PhysicalItem> MapComponents(IEnumerable<Component> components)
    {
        return components
            .Select(c =>
            Data.Entities.PhysicalItem.Create(
                c.TypeId,
                c.SubtypeId,
                c.DisplayName,
                c.FileName,
                c.Mass,
                c.Volume,
                c.CanPlayerOrder))
            .ToList();

    }

    public IEnumerable<Entities.CubeBlock> MapCubeBlocks(SBCData data, IEnumerable<Entities.PhysicalItem> physicalItems, IEnumerable<Entities.Blueprint> blueprints)
    {
        var itemLookup = BuildItemLookup(physicalItems);
        var classEntries = data.BlueprintClassEntries
            .ToLookup(e => e.Class, e => e.BlueprintSubtypeId, StringComparer.InvariantCultureIgnoreCase);
        var blueprintList = blueprints as IReadOnlyCollection<Entities.Blueprint> ?? blueprints.ToList();
        var categoryLookup = BuildCategoryLookup(data.BlockCategories);

        return data.CubeBlocks
            .Select(cb =>
            {
                Entities.CubeBlock? cubeBlock;

                if (cb.BlueprintClasses.Count > 0)
                {
                    var prodCube = Entities.ProductionCubeBlock.Create(
                        cb.TypeId,
                        cb.SubtypeId,
                        cb.DisplayName,
                        cb.FileName,
                        cb.Public,
                        cb.CubeSize.Equals("large", StringComparison.InvariantCultureIgnoreCase) ? CubeSize.LARGE : CubeSize.SMALL,
                        cb.BuildTimeSeconds,
                        cb.PCU,
                        cb.RefineSpeed,
                        cb.MaterialEfficiency,
                        cb.IsAirTight);

                    var subtypeIds = cb.BlueprintClasses.SelectMany(bpc => classEntries[bpc.Class]).ToHashSet();
                    var bps = blueprintList.Where(bp => subtypeIds.Contains(bp.SubTypeId));

                    foreach (var bp in bps)
                    {
                        prodCube.AddBlueprint(bp);
                    }

                    cubeBlock = prodCube;
                }
                else
                {
                    cubeBlock = Entities.CubeBlock.Create(
                        cb.TypeId,
                        cb.SubtypeId,
                        cb.DisplayName,
                        cb.FileName,
                        cb.Public,
                        cb.CubeSize.Equals("large", StringComparison.InvariantCultureIgnoreCase) ? CubeSize.LARGE : CubeSize.SMALL,
                        cb.BuildTimeSeconds,
                        cb.PCU,
                        cb.IsAirTight);
                }

                // CriticalComponent.Count is the zero-based occurrence of the subtype that is critical
                var criticalRemaining = cb.CriticalComponent?.Count ?? -1;
                foreach (var item in cb.Components)
                {
                    bool isCritical = false;
                    if (criticalRemaining >= 0 && cb.CriticalComponent!.Subtype == item.Subtype)
                    {
                        isCritical = criticalRemaining == 0;
                        criticalRemaining--;
                    }

                    var component = itemLookup.GetValueOrDefault(("Component", item.Subtype));
                    if (component is not null)
                        cubeBlock.AddComponent(item.Count, component, isCritical);
                }

                foreach (var category in categoryLookup[(cb.TypeId, cb.SubtypeId)])
                    cubeBlock.AddCategory(category);

                return cubeBlock;
            })
            .ToList();
    }

    private const string OBJECT_BUILDER_PREFIX = "MyObjectBuilder_";

    // ItemIds are "TypeId/SubtypeId"; categories with the same Name across files are merged.
    private static ILookup<(string TypeId, string SubtypeId), Entities.BlockCategory> BuildCategoryLookup(IEnumerable<BlockCategory> categories)
    {
        var entities = new Dictionary<string, Entities.BlockCategory>(StringComparer.InvariantCultureIgnoreCase);
        var pairs = new List<((string, string) Key, Entities.BlockCategory Category)>();

        foreach (var category in categories.Where(c => !string.IsNullOrWhiteSpace(c.Name)))
        {
            if (!entities.TryGetValue(category.Name, out var entity))
            {
                entity = Entities.BlockCategory.Create(category.Name, category.DisplayName);
                entities.Add(category.Name, entity);
            }

            foreach (var item in category.ItemIds)
            {
                var parts = item.ItemId.Trim().Split('/', 2);
                var typeId = parts[0];
                if (typeId.StartsWith(OBJECT_BUILDER_PREFIX, StringComparison.InvariantCultureIgnoreCase))
                    typeId = typeId[OBJECT_BUILDER_PREFIX.Length..];
                var subtypeId = parts.Length > 1 ? parts[1] : string.Empty;
                pairs.Add(((typeId, subtypeId), entity));
            }
        }

        return pairs.ToLookup(p => p.Key, p => p.Category, TypeSubtypeComparer.Instance);
    }

    private sealed class TypeSubtypeComparer : IEqualityComparer<(string TypeId, string SubtypeId)>
    {
        public static readonly TypeSubtypeComparer Instance = new();

        public bool Equals((string TypeId, string SubtypeId) x, (string TypeId, string SubtypeId) y)
            => StringComparer.InvariantCultureIgnoreCase.Equals(x.TypeId, y.TypeId)
            && StringComparer.InvariantCultureIgnoreCase.Equals(x.SubtypeId, y.SubtypeId);

        public int GetHashCode((string TypeId, string SubtypeId) obj)
            => HashCode.Combine(StringComparer.InvariantCultureIgnoreCase.GetHashCode(obj.TypeId),
                                StringComparer.InvariantCultureIgnoreCase.GetHashCode(obj.SubtypeId));
    }

    public IEnumerable<Entities.PhysicalItem> MapPhysicalItems(IEnumerable<PhysicalItem> physicalItems)
    {
        return physicalItems
            .Select(pi =>
                Data.Entities.PhysicalItem.Create(
                    pi.TypeId,
                    pi.SubtypeId,
                    pi.DisplayName,
                    pi.FileName,
                    pi.Mass,
                    pi.Volume,
                    pi.CanPlayerOrder))
                .ToList();
    }
}