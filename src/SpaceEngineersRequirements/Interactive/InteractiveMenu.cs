using MediatR;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Application.Queries.CubeBlock;
using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Entities.Recipies;
using SpaceEngineers.Data.Shared;
using Spectre.Console;

namespace SpaceEngineersRequirements.Interactive;

internal sealed class InteractiveMenu(ISender sender, IReportWriter reportWriter, IRecipeStore recipeStore)
{
    private const string UNCATEGORIZED = "Uncategorized";
    private const string BACK = "<< Back";

    private enum GridFilter { Both, Large, Small }
    private enum OutputTarget { Console, TextFile, CsvFile, JsonFile }

    private CubeBlockCollection? allBlocks;
    private GridFilter gridFilter = GridFilter.Both;

    public async Task<int> RunAsync(Func<CancellationToken, Task<int>> buildDatabase, CancellationToken cancellationToken = default)
    {
        AnsiConsole.Write(new FigletText("SE Requirements").Color(Color.Aqua));

        while (true)
        {
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[aqua]Main Menu[/]")
                .AddChoices("New recipe", "Load recipe", "Build / refresh database", "Exit"));

            switch (choice)
            {
                case "New recipe":
                    if (await EnsureBlocksLoadedAsync(buildDatabase, cancellationToken))
                        await EditRecipeAsync(NewRecipe(), cancellationToken);
                    break;
                case "Load recipe":
                    if (await EnsureBlocksLoadedAsync(buildDatabase, cancellationToken))
                    {
                        var recipe = await LoadRecipeAsync(cancellationToken);
                        if (recipe is not null)
                            await EditRecipeAsync(recipe, cancellationToken);
                    }
                    break;
                case "Build / refresh database":
                    await buildDatabase(cancellationToken);
                    allBlocks = null;
                    break;
                default:
                    return 0;
            }
        }
    }

    private async Task<bool> EnsureBlocksLoadedAsync(Func<CancellationToken, Task<int>> buildDatabase, CancellationToken cancellationToken)
    {
        if (allBlocks is { Count: > 0 })
            return true;

        allBlocks = await TryLoadBlocksAsync(cancellationToken);
        if (allBlocks is { Count: > 0 })
            return true;

        AnsiConsole.MarkupLine("[yellow]No block data found. The requirements database needs to be built first.[/]");
        if (!AnsiConsole.Confirm("Build the database now?"))
            return false;

        if (await buildDatabase(cancellationToken) != 0)
            return false;

        allBlocks = await TryLoadBlocksAsync(cancellationToken);
        return allBlocks is { Count: > 0 };
    }

    private async Task<CubeBlockCollection?> TryLoadBlocksAsync(CancellationToken cancellationToken)
    {
        try
        {
            var result = await AnsiConsole.Status().StartAsync("Loading blocks...",
                _ => sender.Send(new GetCubeBlocksQuery(), cancellationToken));
            if (result.IsFailed)
            {
                foreach (var error in result.Errors)
                    AnsiConsole.MarkupLineInterpolated($"[red]{error.Message}[/]");
                return null;
            }
            return result.Value;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLineInterpolated($"[red]Unable to load blocks: {ex.Message}[/]");
            return null;
        }
    }

    private static Recipe NewRecipe()
    {
        var name = AnsiConsole.Prompt(new TextPrompt<string>("Recipe name:").DefaultValue("New Recipe"));
        var efficiency = AnsiConsole.Prompt(new SelectionPrompt<AssemblerEfficiency>()
            .Title("Assembler efficiency (world setting):")
            .AddChoices(AssemblerEfficiency.Realistic, AssemblerEfficiency.x3, AssemblerEfficiency.x10)
            .UseConverter(e => e == AssemblerEfficiency.Realistic ? "x1 (Realistic)" : e.ToString()));

        return new Recipe { Name = name, AssemblerEfficiency = efficiency };
    }

    private async Task<Recipe?> LoadRecipeAsync(CancellationToken cancellationToken)
    {
        var names = recipeStore.List();
        if (names.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No saved recipes found.[/]");
            return null;
        }

        var name = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Select a recipe:")
            .EnableSearch()
            .AddChoices(names.Append(BACK)));
        if (name == BACK)
            return null;

        var recipe = await recipeStore.LoadAsync(name, cancellationToken);
        if (recipe is null)
        {
            AnsiConsole.MarkupLine("[red]Unable to read recipe.[/]");
            return null;
        }

        var resolution = recipe.Resolve(allBlocks!);
        foreach (var missing in resolution.Missing)
            AnsiConsole.MarkupLineInterpolated($"[yellow]Block not found in database: {missing.DisplayName} ({missing.CubeSize})[/]");

        return recipe;
    }

    private async Task EditRecipeAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        gridFilter = AnsiConsole.Prompt(new SelectionPrompt<GridFilter>()
            .Title("Grid size filter:")
            .AddChoices(GridFilter.Both, GridFilter.Large, GridFilter.Small));

        while (true)
        {
            AnsiConsole.Write(new Rule($"[aqua]{Markup.Escape(recipe.Name)}[/] [grey]({recipe.Items.Count} block types, {recipe.TotalBlocks:n0} blocks, {recipe.AssemblerEfficiency})[/]").LeftJustified());

            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Recipe Menu")
                .PageSize(12)
                .AddChoices(
                    "Browse by category",
                    "Search blocks",
                    "View recipe",
                    "Edit quantity / remove item",
                    "Summary",
                    "Change grid size filter",
                    "Change assembler efficiency",
                    "Save recipe",
                    "Calculate requirements",
                    BACK));

            switch (choice)
            {
                case "Browse by category":
                    BrowseByCategory(recipe);
                    break;
                case "Search blocks":
                    SearchBlocks(recipe);
                    break;
                case "View recipe":
                    ShowRecipe(recipe);
                    break;
                case "Edit quantity / remove item":
                    EditItems(recipe);
                    break;
                case "Summary":
                    ShowSummary(recipe);
                    break;
                case "Change grid size filter":
                    gridFilter = AnsiConsole.Prompt(new SelectionPrompt<GridFilter>()
                        .Title("Grid size filter:")
                        .AddChoices(GridFilter.Both, GridFilter.Large, GridFilter.Small));
                    break;
                case "Change assembler efficiency":
                    recipe.AssemblerEfficiency = AnsiConsole.Prompt(new SelectionPrompt<AssemblerEfficiency>()
                        .Title("Assembler efficiency:")
                        .AddChoices(AssemblerEfficiency.Realistic, AssemblerEfficiency.x3, AssemblerEfficiency.x10)
                        .UseConverter(e => e == AssemblerEfficiency.Realistic ? "x1 (Realistic)" : e.ToString()));
                    break;
                case "Save recipe":
                    var path = await recipeStore.SaveAsync(recipe, cancellationToken);
                    AnsiConsole.MarkupLineInterpolated($"[green]Saved to {path}[/]");
                    break;
                case "Calculate requirements":
                    await CalculateAsync(recipe, cancellationToken);
                    break;
                default:
                    if (recipe.Items.Count > 0 && !AnsiConsole.Confirm("Leave this recipe? Unsaved changes will be lost.", false))
                        break;
                    return;
            }
        }
    }

    private IEnumerable<CubeBlock> FilteredBlocks()
        => allBlocks!
            .Where(b => b.Public && b.Components.Count > 0)
            .Where(b => gridFilter switch
            {
                GridFilter.Large => b.CubeSize == CubeSize.LARGE,
                GridFilter.Small => b.CubeSize == CubeSize.SMALL,
                _ => true
            });

    private static string BlockLabel(CubeBlock block)
        => Markup.Escape($"{block.DisplayName} [{block.CubeSize}]");

    private void BrowseByCategory(Recipe recipe)
    {
        var blocks = FilteredBlocks().ToList();
        var categories = blocks
            .SelectMany(b => b.Categories.Count == 0 ? [UNCATEGORIZED] : b.Categories.Select(c => c.DisplayName))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList();

        while (true)
        {
            var category = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Select a category:")
                .PageSize(20)
                .EnableSearch()
                .AddChoices(categories.Prepend(BACK))
                .UseConverter(Markup.Escape));
            if (category == BACK)
                return;

            var inCategory = blocks
                .Where(b => category == UNCATEGORIZED ? b.Categories.Count == 0 : b.Categories.Any(c => c.DisplayName == category))
                .OrderBy(b => b.DisplayName)
                .ThenBy(b => b.CubeSize)
                .ToList();

            SelectBlocksAndQuantities(recipe, inCategory, $"Blocks in {Markup.Escape(category)}");
        }
    }

    private void SearchBlocks(Recipe recipe)
    {
        var text = AnsiConsole.Prompt(new TextPrompt<string>("Search text (blank to cancel):").AllowEmpty());
        if (string.IsNullOrWhiteSpace(text))
            return;

        var matches = FilteredBlocks()
            .Where(b => b.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || b.SubTypeId.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.DisplayName)
            .ThenBy(b => b.CubeSize)
            .ToList();

        if (matches.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No blocks matched.[/]");
            return;
        }

        SelectBlocksAndQuantities(recipe, matches, $"Results for '{Markup.Escape(text)}'");
    }

    private static void SelectBlocksAndQuantities(Recipe recipe, List<CubeBlock> blocks, string title)
    {
        if (blocks.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No blocks available.[/]");
            return;
        }

        var selected = AnsiConsole.Prompt(new MultiSelectionPrompt<CubeBlock>()
            .Title($"{title} [grey](space to select, enter to confirm)[/]")
            .PageSize(20)
            .NotRequired()
            .AddChoices(blocks)
            .UseConverter(BlockLabel));

        foreach (var block in selected)
        {
            var qty = AnsiConsole.Prompt(new TextPrompt<int>($"Quantity of {BlockLabel(block)}:")
                .DefaultValue(1)
                .Validate(q => q > 0 ? ValidationResult.Success() : ValidationResult.Error("Quantity must be greater than 0")));
            recipe.Add(block, qty);
        }

        if (selected.Count > 0)
            AnsiConsole.MarkupLineInterpolated($"[green]Added {selected.Count} block type(s).[/]");
    }

    private static void ShowRecipe(Recipe recipe)
    {
        if (recipe.Items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Recipe is empty.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded).Title(Markup.Escape(recipe.Name));
        table.AddColumn("Block");
        table.AddColumn("Size");
        table.AddColumn(new TableColumn("Quantity").RightAligned());
        foreach (var item in recipe.Items.OrderBy(i => i.DisplayName))
            table.AddRow(Markup.Escape(item.DisplayName), item.CubeSize.ToString(), item.Quantity.ToString("n0"));
        AnsiConsole.Write(table);
    }

    private static void EditItems(Recipe recipe)
    {
        if (recipe.Items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Recipe is empty.[/]");
            return;
        }

        var back = new RecipeItem { DisplayName = BACK };
        var item = AnsiConsole.Prompt(new SelectionPrompt<RecipeItem>()
            .Title("Select an item to edit:")
            .PageSize(20)
            .EnableSearch()
            .AddChoices(recipe.Items.OrderBy(i => i.DisplayName).Append(back))
            .UseConverter(i => i == back ? BACK : Markup.Escape($"{i.DisplayName} [{i.CubeSize}] x{i.Quantity}")));
        if (item == back)
            return;

        var action = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices("Change quantity", "Remove", BACK));
        if (action == "Remove")
        {
            recipe.Remove(item);
            AnsiConsole.MarkupLine("[green]Removed.[/]");
        }
        else if (action == "Change quantity")
        {
            var qty = AnsiConsole.Prompt(new TextPrompt<int>("New quantity (0 removes):")
                .DefaultValue(item.Quantity)
                .Validate(q => q >= 0 ? ValidationResult.Success() : ValidationResult.Error("Quantity cannot be negative")));
            recipe.SetQuantity(item, qty);
        }
    }

    private void ShowSummary(Recipe recipe)
    {
        var resolution = recipe.Resolve(allBlocks!);
        var pcu = resolution.Blocks.Sum(b => (long)b.Block.PCU * b.Quantity);
        var buildTime = resolution.Blocks.Sum(b => b.Block.BuildTimeSeconds * b.Quantity);

        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow("Block types", recipe.Items.Count.ToString("n0"));
        grid.AddRow("Total blocks", recipe.TotalBlocks.ToString("n0"));
        grid.AddRow("Total PCU", pcu.ToString("n0"));
        grid.AddRow("Build time (welder, base)", TimeSpan.FromSeconds((double)buildTime).ToString(@"d\.hh\:mm\:ss"));
        grid.AddRow("Assembler efficiency", recipe.AssemblerEfficiency.ToString());
        AnsiConsole.Write(new Panel(grid).Header("Summary").Border(BoxBorder.Rounded));
    }

    private async Task CalculateAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        if (recipe.Items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Add some blocks first.[/]");
            return;
        }

        var resolution = recipe.Resolve(allBlocks!);
        var blueprint = ShipBlueprint.Create(recipe.Name, resolution.Blocks, allBlocks!, recipe.AssemblerEfficiency);
        if (blueprint.IsFailed)
        {
            foreach (var error in blueprint.Errors)
                AnsiConsole.MarkupLineInterpolated($"[red]{error.Message}[/]");
            return;
        }

        var sections = AnsiConsole.Prompt(new MultiSelectionPrompt<ReportSections>()
            .Title("What would you like to output?")
            .AddChoices(ReportSections.Components, ReportSections.Assemblers, ReportSections.Ingots, ReportSections.Refineries, ReportSections.Ores)
            .Select(ReportSections.Components)
            .Select(ReportSections.Ingots)
            .Select(ReportSections.Ores))
            .Aggregate(ReportSections.None, (acc, s) => acc | s);

        ProductionCubeBlock? refinery = null;
        if ((sections & ReportSections.Ores) != 0)
        {
            refinery = SelectRefinery(blueprint.Value.RefineryRecipes);
            if (refinery is null && blueprint.Value.RefineryRecipes.Count > 0)
                return;
        }

        var options = new ReportOptions(sections, refinery);

        var targets = AnsiConsole.Prompt(new MultiSelectionPrompt<OutputTarget>()
            .Title("Where should the output go?")
            .AddChoices(OutputTarget.Console, OutputTarget.TextFile, OutputTarget.CsvFile, OutputTarget.JsonFile)
            .Select(OutputTarget.Console));

        var baseName = "RECIPE_" + FileNameHelper.Clean(recipe.Name);
        foreach (var target in targets)
        {
            switch (target)
            {
                case OutputTarget.Console:
                    RecipeConsoleRenderer.Render(blueprint.Value, options);
                    break;
                case OutputTarget.TextFile:
                    await WriteFileAsync(baseName + ".txt", reportWriter.CreateReport(blueprint.Value, options), cancellationToken);
                    break;
                case OutputTarget.CsvFile:
                    await WriteFileAsync(baseName + ".csv", RecipeReportExporter.ToCsv(RecipeReportExporter.BuildRows(blueprint.Value, options)), cancellationToken);
                    break;
                case OutputTarget.JsonFile:
                    await WriteFileAsync(baseName + ".json", RecipeReportExporter.ToJson(recipe.Name, RecipeReportExporter.BuildRows(blueprint.Value, options)), cancellationToken);
                    break;
            }
        }
    }

    private static ProductionCubeBlock? SelectRefinery(IReadOnlyCollection<RefineryRecipe> recipes)
    {
        if (recipes.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No refinery can produce all the required ingots.[/]");
            return null;
        }

        var choices = recipes.Select(r => r.Refinery).ToList();
        var chosen = AnsiConsole.Prompt(new SelectionPrompt<ProductionCubeBlock>()
            .Title("Which refinery will refine the ore?")
            .AddChoices(choices)
            .UseConverter(r => Markup.Escape($"{r.DisplayName} [{r.CubeSize}] (efficiency {RefineryYield.GetEfficiency(r, 0):0.##})")));
        return chosen;
    }

    private static async Task WriteFileAsync(string fileName, string content, CancellationToken cancellationToken)
    {
        var target = AnsiConsole.Prompt(new TextPrompt<string>("File name:").DefaultValue(fileName));
        await File.WriteAllTextAsync(target, content, cancellationToken);
        AnsiConsole.MarkupLineInterpolated($"[green]Written {Path.GetFullPath(target)}[/]");
    }
}
