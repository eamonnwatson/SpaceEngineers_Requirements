using FluentResults;
using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities.Blueprints;
using SpaceEngineers.Data.Entities.Recipies;
using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Data.Entities;

/// <summary>
/// The calculated requirements (components, ingots, ores and capable production blocks) to build a blueprint or recipe.
/// Instances are created through <c>Create</c>, which performs all calculations.
/// </summary>
public class ShipBlueprint
{
    private const string STONE_TO_INGOT_SUBTYPE = "StoneOreToIngot";
    private const string INGOT_TYPE = "Ingot";
    private const string GRAVEL_SUBTYPE = "Stone";

    public string GridName { get; private init; }
    public AssemblerEfficiency AssemblerEfficiency { get; private init; }
    public CubeBlockCollection AllSpaceEngineersCubeBlocks { get; private init; }
    public IReadOnlyCollection<ProductionCubeBlock> ProductionBlocks { get; private init; }
    public IReadOnlyCollection<BlueprintCubeBlock> ShipBlocks { get; private init; }
    public CubeBlockCollection FoundBlocks { get; private init; }
    public IReadOnlyCollection<BlueprintCubeBlock> NotFoundBlocks { get; private init; }
    public IReadOnlyCollection<PhysicalItemListItem> ComponentsNeeded { get; private init; }
    public AssemblerRecipe AssemblerRecipe { get; private set; } = default!;
    public List<RefineryRecipe> RefineryRecipes { get; private set; } = [];

    private ShipBlueprint(string gridName, CubeBlockCollection allSpaceEngineersBlocks, IEnumerable<BlueprintCubeBlock> shipBlocks, BlueprintCubeBlockResult blueprintCubeBlockResult, AssemblerEfficiency assemblerEfficiency)
        : this(gridName, allSpaceEngineersBlocks, shipBlocks, blueprintCubeBlockResult, blueprintCubeBlockResult.Found.GetComponents(), assemblerEfficiency)
    {
    }

    private ShipBlueprint(string gridName, CubeBlockCollection allSpaceEngineersBlocks, IEnumerable<BlueprintCubeBlock> shipBlocks, BlueprintCubeBlockResult blueprintCubeBlockResult, IEnumerable<PhysicalItemListItem> componentsNeeded, AssemblerEfficiency assemblerEfficiency)
    {
        GridName = gridName;
        AssemblerEfficiency = assemblerEfficiency;
        AllSpaceEngineersCubeBlocks = allSpaceEngineersBlocks;
        ShipBlocks = shipBlocks.ToList();
        FoundBlocks = blueprintCubeBlockResult.Found;
        NotFoundBlocks = blueprintCubeBlockResult.NotFound.ToList();
        ComponentsNeeded = componentsNeeded.ToList();
        ProductionBlocks = AllSpaceEngineersCubeBlocks.GetProductionCubeBlocks().ToList();
    }

    /// <summary>Creates a requirements calculation from the blocks of a parsed blueprint grid.</summary>
    /// <returns>The calculation, or a failed result when no single assembler or refinery can produce everything required.</returns>
    public static Result<ShipBlueprint> Create(string gridName, CubeBlockCollection allSpaceEngineersBlocks, IEnumerable<BlueprintCubeBlock> shipBlocks, BlueprintCubeBlockResult blueprintCubeBlockResult, AssemblerEfficiency assemblerEfficiency = AssemblerEfficiency.x3)
    {
        var blueprint = new ShipBlueprint(gridName, allSpaceEngineersBlocks, shipBlocks, blueprintCubeBlockResult, assemblerEfficiency);
        return Calculate(blueprint);
    }

    /// <summary>Creates a requirements calculation from block definitions and quantities (interactive recipes). Items with a quantity of zero or less are ignored.</summary>
    public static Result<ShipBlueprint> Create(string recipeName, IEnumerable<(CubeBlock Block, int Quantity)> recipeBlocks, CubeBlockCollection allSpaceEngineersBlocks, AssemblerEfficiency assemblerEfficiency = AssemblerEfficiency.x3)
    {
        var items = recipeBlocks.Where(r => r.Quantity > 0).ToList();
        var found = new CubeBlockCollection(items.Select(i => i.Block).Distinct());
        var components = items
            .SelectMany(i => i.Block.Components.Select(c => PhysicalItemListItem.Create(c.Quantity * i.Quantity, c.Component)))
            .GroupBy(c => c.Component)
            .Select(g => PhysicalItemListItem.Create(g.Sum(c => c.Quantity), g.Key))
            .OrderByDescending(c => c.Quantity)
            .ToList();

        var blueprint = new ShipBlueprint(recipeName, allSpaceEngineersBlocks, [], new BlueprintCubeBlockResult(found), components, assemblerEfficiency);
        return Calculate(blueprint);
    }

    private static Result<ShipBlueprint> Calculate(ShipBlueprint blueprint)
    {
        var assemblerRecipe = blueprint.CreateAssemblerRecipe();
        if (assemblerRecipe.IsFailed)
            return assemblerRecipe.ToResult();
        blueprint.AssemblerRecipe = assemblerRecipe.Value;

        var refineryRecipes = GetRefineryRecipes(blueprint.AssemblerRecipe);
        if (refineryRecipes.IsFailed)
            return refineryRecipes.ToResult();
        blueprint.RefineryRecipes = refineryRecipes.Value;

        return blueprint;
    }

    private static Result<List<RefineryRecipe>> GetRefineryRecipes(AssemblerRecipe recipe)
    {
        if (recipe.Ingots.Count == 0)
            return new List<RefineryRecipe>();

        if (recipe.RefineriesThatCanCraftIngots.Count == 0)
            return Result.Fail("No single refinery can produce all of the required ingots.");

        // Each refinery is calculated twice: bare, and with the maximum number of yield modules.
        var output = new List<RefineryRecipe>();
        foreach (var refinery in recipe.RefineriesThatCanCraftIngots)
        {
            var bareEfficiency = RefineryYield.GetEfficiency(refinery, 0);
            var fullEfficiency = RefineryYield.GetEfficiency(refinery, RefineryYield.MaxYieldModules);

            var stone = GetStone(recipe.Ingots, refinery, bareEfficiency);
            var ores = GetOres([.. recipe.Ingots], refinery, bareEfficiency);
            if (ores.IsFailed)
                return ores.ToResult();

            var stoneYield = GetStone(recipe.Ingots, refinery, fullEfficiency);
            var oresYield = GetOres([.. recipe.Ingots], refinery, fullEfficiency);
            if (oresYield.IsFailed)
                return oresYield.ToResult();

            output.Add(new RefineryRecipe(refinery)
            {
                Ores = ores.Value,
                Stone = stone,
                OresWithYieldModules = oresYield.Value,
                StoneWithYieldModules = stoneYield
            });
        }

        // Flag only the first refinery of each identical blueprint set so reports can skip duplicates.
        List<RefineryRecipe> distinctRefinery = [];
        foreach (var item in output)
        {
            if (!distinctRefinery.Any(d => d.Refinery.Blueprints.SequenceEqual(item.Refinery.Blueprints)))
            {
                item.Distinct = true;
                distinctRefinery.Add(item);
            }
        }

        return output;
    }

    private static PhysicalItemListItem? GetStone(IEnumerable<PhysicalItemListItem> ingots, ProductionCubeBlock refinery, decimal efficiency)
    {
        PhysicalItemListItem? max = null;

        foreach (var ingotListItem in ingots)
        {
            var bp = refinery.GetBlueprintsToCraftIngots(ingotListItem.Component)
                .FirstOrDefault(bp => IsStoneBlueprint(bp));
            if (bp is null)
                continue;

            var result = bp.Results.First(r => r.Component == ingotListItem.Component);
            var qty = ingotListItem.Quantity / (result.Quantity * efficiency);
            foreach (var p in bp.Prerequisites)
            {
                var needed = p.Quantity * qty;
                if (max is null || needed > max.Quantity)
                    max = PhysicalItemListItem.Create(needed, p.Component);
            }
        }

        return max;
    }

    private static Result<List<PhysicalItemListItem>> GetOres(List<PhysicalItemListItem> ingots, ProductionCubeBlock refinery, decimal efficiency)
    {
        var oreList = new List<PhysicalItemListItem>();

        // checks to see if Gravel is included in Recipe and if so gathers the amount of stone needed for it.
        // Also removes ingot amounts of Iron/Nickel/Silicone based on stone needed since that will be refined into those ingots on top of gravel
        var gravel = GetGravel(ingots, refinery, efficiency);
        if (gravel.IsFailed)
            return gravel.ToResult();

        foreach (var ingotListItem in ingots)
        {
            var bps = refinery.GetBlueprintsToCraftIngots(ingotListItem.Component).Where(bp => !IsStoneBlueprint(bp)).ToList();
            if (bps.Count == 0)
                continue;

            if (bps.Count != 1)
                return Result.Fail($"Refinery '{refinery.DisplayName}' has {bps.Count} non-stone blueprints producing '{ingotListItem.Component.DisplayName}'.");

            var bp = bps[0];
            var result = bp.Results.First(r => r.Component == ingotListItem.Component);
            var qty = ingotListItem.Quantity / (result.Quantity * efficiency);
            oreList.AddRange(bp.Prerequisites.Select(p => PhysicalItemListItem.Create(p.Quantity * qty, p.Component)));
        }

        if (gravel.Value is not null)
            oreList.Add(gravel.Value);

        return oreList
            .Where(a => a.Quantity > 0)
            .GroupBy(a => a.Component)
            .Select(g => PhysicalItemListItem.Create(g.Sum(p => p.Quantity), g.Key))
            .OrderByDescending(a => a.Quantity)
            .ToList();
    }

    private static Result<PhysicalItemListItem?> GetGravel(List<PhysicalItemListItem> ingots, ProductionCubeBlock refinery, decimal efficiency)
    {
        var gravel = ingots.FirstOrDefault(i => IsGravel(i.Component));
        if (gravel is null)
            return Result.Ok<PhysicalItemListItem?>(null);

        ingots.Remove(gravel);
        var bps = refinery.GetBlueprintsToCraftIngots(gravel.Component).ToList();

        if (bps.Count != 1)
            return Result.Fail($"Refinery '{refinery.DisplayName}' has {bps.Count} blueprints producing gravel; expected exactly one.");

        var bp = bps[0];
        if (bp.Prerequisites.Count == 0)
            return Result.Fail($"Gravel blueprint '{bp.SubTypeId}' has no prerequisites.");

        var input = bp.Prerequisites[0];
        var gravelResult = bp.Results.First(r => r.Component == gravel.Component);
        var runs = gravel.Quantity / (gravelResult.Quantity * efficiency);
        var stone = PhysicalItemListItem.Create(input.Quantity * runs, input.Component);

        foreach (var byProduct in bp.Results.Where(r => r.Component != gravel.Component))
        {
            var index = ingots.FindIndex(a => a.Component == byProduct.Component);
            if (index < 0)
                continue;

            var ingot = ingots[index];
            ingots[index] = PhysicalItemListItem.Create(Math.Max(0, ingot.Quantity - byProduct.Quantity * efficiency * runs), ingot.Component);
        }

        return Result.Ok<PhysicalItemListItem?>(stone);
    }

    private static bool IsStoneBlueprint(Blueprint bp)
        => bp.SubTypeId.Contains(STONE_TO_INGOT_SUBTYPE, StringComparison.InvariantCultureIgnoreCase);

    private static bool IsGravel(PhysicalItem item)
        => item.TypeId.EndsWith(INGOT_TYPE, StringComparison.Ordinal) && item.SubTypeId == GRAVEL_SUBTYPE;

    private List<ProductionCubeBlock> GetProductionBlocksThatCanCreate(IReadOnlyCollection<PhysicalItemListItem> items)
        => ProductionBlocks.Where(pb => items.All(i => pb.CanCreateComponent(i.Component))).ToList();

    private Result<AssemblerRecipe> CreateAssemblerRecipe()
    {
        var assemblers = GetProductionBlocksThatCanCreate(ComponentsNeeded);
        if (assemblers.Count == 0)
            return Result.Fail("No single assembler can produce all of the required components.");

        var ingots = GetIngotsNeededToCraftComponents(ComponentsNeeded, assemblers[0]);
        return new AssemblerRecipe(assemblers)
        {
            Ingots = ingots,
            RefineriesThatCanCraftIngots = GetProductionBlocksThatCanCreate(ingots)
        };
    }

    private List<PhysicalItemListItem> GetIngotsNeededToCraftComponents(IEnumerable<PhysicalItemListItem> componentList, ProductionCubeBlock productionCubeBlock)
    {
        var ingotList = new List<PhysicalItemListItem>();

        foreach (var componentItem in componentList)
        {
            var bp = productionCubeBlock.GetBlueprintToCraftComponent(componentItem.Component);
            if (bp is null)
                continue;

            var result = bp.Results.First(r => r.Component == componentItem.Component);
            var qty = componentItem.Quantity / result.Quantity;
            ingotList.AddRange(bp.Prerequisites.Select(p => PhysicalItemListItem.Create(p.Quantity * qty / ((decimal)AssemblerEfficiency), p.Component)));
        }

        return ingotList
            .GroupBy(pi => pi.Component)
            .Select(g => PhysicalItemListItem.Create(g.Sum(p => p.Quantity), g.Key))
            .OrderByDescending(p => p.Quantity)
            .ToList();
    }
}
