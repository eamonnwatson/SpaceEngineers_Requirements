using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Shared;
using Spectre.Console;

namespace SpaceEngineersRequirements.Interactive;

internal static class RecipeConsoleRenderer
{
    public static void Render(ShipBlueprint blueprint, ReportOptions options)
    {
        AnsiConsole.Write(new Rule($"[aqua]{Markup.Escape(blueprint.GridName)}[/]"));

        if (options.Includes(ReportSections.Components))
            WriteItems("Components", blueprint.ComponentsNeeded);

        if (options.Includes(ReportSections.Assemblers))
            WriteNames("Assemblers capable of producing components", blueprint.AssemblerRecipe.Assemblers.Select(a => $"{a.DisplayName} [{a.CubeSize}]"));

        if (options.Includes(ReportSections.Ingots))
            WriteItems($"Ingots (assembler efficiency {blueprint.AssemblerEfficiency})", blueprint.AssemblerRecipe.Ingots);

        if (options.Includes(ReportSections.Refineries))
            WriteNames("Refineries capable of producing ingots", blueprint.RefineryRecipes.Select(r => $"{r.Refinery.DisplayName} [{r.Refinery.CubeSize}]"));

        if (options.Includes(ReportSections.Ores))
            WriteOres(blueprint, options);
    }

    private static void WriteItems(string title, IEnumerable<PhysicalItemListItem> items)
    {
        var table = new Table().Border(TableBorder.Rounded).Title(Markup.Escape(title));
        table.AddColumn("Item");
        table.AddColumn(new TableColumn("Quantity").RightAligned());
        foreach (var item in items)
            table.AddRow(Markup.Escape(item.Component.DisplayName), Math.Ceiling(item.Quantity).ToString("n0"));
        AnsiConsole.Write(table);
    }

    private static void WriteNames(string title, IEnumerable<string> names)
    {
        var table = new Table().Border(TableBorder.Rounded).Title(Markup.Escape(title));
        table.AddColumn("Name");
        foreach (var name in names)
            table.AddRow(Markup.Escape(name));
        AnsiConsole.Write(table);
    }

    private static void WriteOres(ShipBlueprint blueprint, ReportOptions options)
    {
        var modules = RefineryYield.MaxYieldModules;
        var bonus = (RefineryYield.GetModuleMultiplier(modules) - 1) * 100;

        foreach (var recipe in RecipeReportExporter.SelectRefineryRecipes(blueprint, options))
        {
            var table = new Table().Border(TableBorder.Rounded)
                .Title(Markup.Escape($"Ores needed - {recipe.Refinery.DisplayName} [{recipe.Refinery.CubeSize}]"));
            table.AddColumn("Ore");
            table.AddColumn(new TableColumn("Bare refinery").RightAligned());
            table.AddColumn(new TableColumn($"With {modules} yield modules").RightAligned());

            foreach (var ore in recipe.Ores)
            {
                var withYield = recipe.OresWithYieldModules.FirstOrDefault(o => o.Component == ore.Component)?.Quantity ?? 0;
                table.AddRow(Markup.Escape(ore.Component.DisplayName), Math.Ceiling(ore.Quantity).ToString("n0"), Math.Ceiling(withYield).ToString("n0"));
            }

            if (recipe.Stone is not null)
            {
                table.AddEmptyRow();
                table.AddRow($"[grey]Stone alternative*[/]", Math.Ceiling(recipe.Stone.Quantity).ToString("n0"),
                    Math.Ceiling(recipe.StoneWithYieldModules?.Quantity ?? 0).ToString("n0"));
            }

            AnsiConsole.Write(table);

            var note = $"[yellow]Note:[/] Ore amounts are based on a [bold]bare refinery[/] (material efficiency {RefineryYield.GetEfficiency(recipe.Refinery, 0):0.##}, no modules).\n" +
                       $"With {modules} yield modules installed the refinery yield increases by ~{bonus:n1}% (each module x{RefineryYield.YieldModuleMultiplierPerModule:0.####}), " +
                       "so less ore is required as shown in the second column.";
            if (recipe.Stone is not null)
                note += "\n[grey]* Stone alone can supply all Iron/Nickel/Silicon if you do not wish to mine those ores.[/]";

            AnsiConsole.Write(new Panel(new Markup(note)).Border(BoxBorder.Rounded));
        }
    }
}
