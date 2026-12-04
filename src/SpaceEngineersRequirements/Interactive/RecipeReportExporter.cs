using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Entities.Recipies;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace SpaceEngineersRequirements.Interactive;

internal sealed record RecipeReportRow(string Section, string Item, decimal? Quantity, decimal? QuantityWithYieldModules);

internal static class RecipeReportExporter
{
    public static IEnumerable<RefineryRecipe> SelectRefineryRecipes(ShipBlueprint blueprint, ReportOptions options)
        => options.Refinery is null
            ? blueprint.RefineryRecipes.Where(r => r.Distinct)
            : blueprint.RefineryRecipes.Where(r => r.Refinery == options.Refinery);

    public static List<RecipeReportRow> BuildRows(ShipBlueprint blueprint, ReportOptions options)
    {
        var rows = new List<RecipeReportRow>();

        if (options.Includes(ReportSections.Components))
            rows.AddRange(blueprint.ComponentsNeeded.Select(c => new RecipeReportRow("Components", c.Component.DisplayName, Math.Ceiling(c.Quantity), null)));

        if (options.Includes(ReportSections.Assemblers))
            rows.AddRange(blueprint.AssemblerRecipe.Assemblers.Select(a => new RecipeReportRow("Assemblers", a.DisplayName, null, null)));

        if (options.Includes(ReportSections.Ingots))
            rows.AddRange(blueprint.AssemblerRecipe.Ingots.Select(i => new RecipeReportRow("Ingots", i.Component.DisplayName, Math.Ceiling(i.Quantity), null)));

        if (options.Includes(ReportSections.Refineries))
            rows.AddRange(blueprint.RefineryRecipes.Select(r => new RecipeReportRow("Refineries", r.Refinery.DisplayName, null, null)));

        if (options.Includes(ReportSections.Ores))
        {
            foreach (var recipe in SelectRefineryRecipes(blueprint, options))
            {
                var section = $"Ores ({recipe.Refinery.DisplayName})";
                foreach (var ore in recipe.Ores)
                {
                    var withYield = recipe.OresWithYieldModules.FirstOrDefault(o => o.Component == ore.Component)?.Quantity;
                    rows.Add(new RecipeReportRow(section, ore.Component.DisplayName, Math.Ceiling(ore.Quantity), withYield is null ? null : Math.Ceiling(withYield.Value)));
                }

                if (recipe.Stone is not null)
                {
                    var stoneYield = recipe.StoneWithYieldModules?.Quantity;
                    rows.Add(new RecipeReportRow($"Stone Alternative ({recipe.Refinery.DisplayName})", recipe.Stone.Component.DisplayName,
                        Math.Ceiling(recipe.Stone.Quantity), stoneYield is null ? null : Math.Ceiling(stoneYield.Value)));
                }
            }
        }

        return rows;
    }

    public static string ToCsv(IEnumerable<RecipeReportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Section,Item,Quantity,QuantityWithYieldModules");
        foreach (var row in rows)
        {
            sb.Append(Escape(row.Section)).Append(',')
              .Append(Escape(row.Item)).Append(',')
              .Append(row.Quantity?.ToString(CultureInfo.InvariantCulture)).Append(',')
              .AppendLine(row.QuantityWithYieldModules?.ToString(CultureInfo.InvariantCulture));
        }
        return sb.ToString();
    }

    public static string ToJson(string name, IEnumerable<RecipeReportRow> rows)
    {
        var payload = new { Name = name, Rows = rows };
        return JsonSerializer.Serialize(payload, RecipeStore.JsonOptions);
    }

    private static string Escape(string value)
    {
        if (value.IndexOfAny([',', '"', '\n', '\r']) < 0)
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
