using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Shared;
using SpaceEngineers.Data.Entities.Blueprints;
using SpaceEngineers.Data.Entities.Recipies;
using System.Text;

namespace SpaceEngineersRequirements.Infrastructure;

internal class ReportWriter() : IReportWriter
{
    private readonly StringBuilder sb = new();
    private readonly string underline = new('-', 20);
    public string CreateReport(ShipBlueprint shipBlueprint)
    {
        sb.Clear();

        WriteTitle(shipBlueprint.GridName);
        WriteNotFoundBlocks(shipBlueprint.NotFoundBlocks);

        sb.AppendLine($"{shipBlueprint.FoundBlocks.Count} Blocks Found");
        sb.AppendLine();

        WriteComponents(shipBlueprint.ComponentsNeeded);
        WriteAssemblers(shipBlueprint.AssemblerRecipe);
        WriteIngots(shipBlueprint.AssemblerRecipe.Ingots);
        WriteRefineries(shipBlueprint.RefineryRecipes);

        return sb.ToString();
    }

    public string CreateReport(ShipBlueprint shipBlueprint, ReportOptions options)
    {
        sb.Clear();

        WriteTitle(shipBlueprint.GridName);
        WriteNotFoundBlocks(shipBlueprint.NotFoundBlocks);

        if (options.Includes(ReportSections.Components))
            WriteComponents(shipBlueprint.ComponentsNeeded);
        if (options.Includes(ReportSections.Assemblers))
            WriteAssemblers(shipBlueprint.AssemblerRecipe);
        if (options.Includes(ReportSections.Ingots))
            WriteIngots(shipBlueprint.AssemblerRecipe.Ingots);
        if (options.Includes(ReportSections.Refineries))
            WriteRefineryList(shipBlueprint.RefineryRecipes);
        if (options.Includes(ReportSections.Ores))
        {
            var recipes = options.Refinery is null
                ? shipBlueprint.RefineryRecipes.Where(r => r.Distinct)
                : shipBlueprint.RefineryRecipes.Where(r => r.Refinery == options.Refinery);
            foreach (var recipe in recipes)
                WriteOres(recipe);
        }

        return sb.ToString();
    }
    private void WriteTitle(string title)
    {
        sb.AppendLine(title);
        sb.AppendLine(underline);
        sb.AppendLine();

    }
    private void WriteNotFoundBlocks(IReadOnlyCollection<BlueprintCubeBlock> notFoundBlocks)
    {
        if (notFoundBlocks.Count != 0)
        {
            sb.AppendLine("Not Found Blocks");
            sb.AppendLine(new string('-', 20));
            foreach (var item in notFoundBlocks)
            {
                sb.AppendLine($"{IfEmpty(item.TypeId)}/{IfEmpty(item.SubTypeId)} ({item.CubeSize})");
            }
            sb.AppendLine();
        }
    }
    private void WriteComponents(IReadOnlyCollection<PhysicalItemListItem> componentsNeeded)
    {
        sb.AppendLine("Components Used");
        sb.AppendLine(new string('-', 20));
        foreach (var item in componentsNeeded)
        {
            sb.AppendLine($"{item.Quantity,-10:n0} {item.Component.DisplayName}");
        }
        sb.AppendLine();
    }
    private void WriteAssemblers(AssemblerRecipe assemblerRecipe)
    {
        sb.AppendLine("Assemblers Capable of Producing Components");
        sb.AppendLine(new string('-', 20));
        foreach (var item in assemblerRecipe.Assemblers)
        {
            sb.AppendLine($"{item.DisplayName}");
        }
        sb.AppendLine();
    }
    private void WriteIngots(IReadOnlyCollection<PhysicalItemListItem> ingots)
    {
        sb.AppendLine("Ingots Needed");
        sb.AppendLine(new string('-', 20));
        foreach (var item in ingots)
        {
            sb.AppendLine($"{item.Quantity,-10:n0} {item.Component.DisplayName}");
        }
        sb.AppendLine();
    }
    private void WriteRefineries(List<RefineryRecipe> refineryRecipes)
    {
        WriteRefineryList(refineryRecipes);

        foreach (var refinery in refineryRecipes.Where(a => a.Distinct))
        {
            sb.AppendLine();
            WriteOres(refinery);
        }
    }

    private void WriteRefineryList(IEnumerable<RefineryRecipe> refineryRecipes)
    {
        sb.AppendLine("Refineries Capable of Producing Ingots");
        sb.AppendLine(new string('-', 20));
        foreach (var item in refineryRecipes)
        {
            sb.AppendLine($"{item.Refinery.DisplayName}");
        }
        sb.AppendLine();
    }

    private void WriteOres(RefineryRecipe refinery)
    {
        var yieldPercent = (RefineryYield.GetModuleMultiplier(RefineryYield.MaxYieldModules) - 1) * 100;

        sb.AppendLine($"Ores Needed {refinery.Refinery.DisplayName}");
        sb.AppendLine("** BARE REFINERY AMOUNTS (NO YIELD MODULES)");
        sb.AppendLine($"** WITH {RefineryYield.MaxYieldModules} YIELD MODULES (+{yieldPercent:n1}% YIELD) SHOWN IN SECOND COLUMN");
        sb.AppendLine(new string('-', 20));
        sb.AppendLine($"{"Bare",-12} {"Yield x" + RefineryYield.MaxYieldModules,-12} Ore");
        foreach (var item in refinery.Ores)
        {
            var withYield = refinery.OresWithYieldModules.FirstOrDefault(o => o.Component == item.Component)?.Quantity ?? 0;
            sb.AppendLine($"{item.Quantity,-12:n0} {withYield,-12:n0} {item.Component.DisplayName}");
        }
        sb.AppendLine();
        if (refinery.Stone is null)
            return;

        sb.AppendLine("Stone Needed for All Silicon/Nickel/Iron Requirements");
        sb.AppendLine("** ONLY IF YOU DO NOT WISH TO MINE SILICON/NICKEL/IRON");
        sb.AppendLine(new string('-', 20));
        sb.AppendLine($"{refinery.Stone.Quantity,-12:n0} {refinery.StoneWithYieldModules?.Quantity ?? 0,-12:n0} {refinery.Stone.Component.DisplayName}");
        sb.AppendLine();
    }
    private static string IfEmpty(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "\"\"";

        return value;
    }

}