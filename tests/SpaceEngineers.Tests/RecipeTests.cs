using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Shared;
using SpaceEngineersRequirements.Interactive;

namespace SpaceEngineers.Tests;

public class RecipeTests
{
    [Fact]
    public void ShipBlueprintCreate_FromRecipe_MultipliesComponentQuantities()
    {
        var data = new TestData();
        var all = new CubeBlockCollection(data.AllBlocks);

        var result = ShipBlueprint.Create("Test", [(data.ArmorBlock, 2), (data.ArmorBlock, 4)], all, AssemblerEfficiency.x3);

        Assert.True(result.IsSuccess);
        var component = Assert.Single(result.Value.ComponentsNeeded);
        Assert.Equal(150, component.Quantity);
        var ingot = Assert.Single(result.Value.AssemblerRecipe.Ingots);
        Assert.Equal(1050, ingot.Quantity);
    }

    [Fact]
    public void ShipBlueprintCreate_FromRecipe_CalculatesBareAndYieldModuleOres()
    {
        var data = new TestData();
        var all = new CubeBlockCollection(data.AllBlocks);

        var result = ShipBlueprint.Create("Test", [(data.ArmorBlock, 6)], all, AssemblerEfficiency.x3);

        var refinery = Assert.Single(result.Value.RefineryRecipes);
        var ore = Assert.Single(refinery.Ores);
        Assert.Equal(1500, ore.Quantity);

        var oreYield = Assert.Single(refinery.OresWithYieldModules);
        Assert.Equal(1500 / Math.Sqrt(2), (double)oreYield.Quantity, 3);

        Assert.NotNull(refinery.Stone);
        Assert.Equal(21000, refinery.Stone.Quantity);
    }

    [Fact]
    public void RefineryYield_FourModules_IsSquareRootOfTwo()
    {
        Assert.Equal(Math.Sqrt(2), (double)RefineryYield.GetModuleMultiplier(4), 6);
        Assert.Equal(1m, RefineryYield.GetModuleMultiplier(0));
    }

    [Fact]
    public void Recipe_AddMergesAndSetQuantityZeroRemoves()
    {
        var data = new TestData();
        var recipe = new Recipe();

        recipe.Add(data.ArmorBlock, 2);
        recipe.Add(data.ArmorBlock, 3);

        var item = Assert.Single(recipe.Items);
        Assert.Equal(5, item.Quantity);

        recipe.SetQuantity(item, 0);
        Assert.Empty(recipe.Items);
    }

    [Fact]
    public async Task RecipeStore_SaveAndLoad_RoundTrips()
    {
        var data = new TestData();
        var folder = Path.Combine(Path.GetTempPath(), "se_recipes_" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new RecipeStore(folder);
            var recipe = new Recipe { Name = "My Ship", AssemblerEfficiency = AssemblerEfficiency.x10 };
            recipe.Add(data.ArmorBlock, 7);

            await store.SaveAsync(recipe, CancellationToken.None);
            var loaded = await store.LoadAsync("My Ship", CancellationToken.None);

            Assert.NotNull(loaded);
            Assert.Equal(AssemblerEfficiency.x10, loaded.AssemblerEfficiency);
            var item = Assert.Single(loaded.Items);
            Assert.Equal(7, item.Quantity);
            Assert.True(item.Matches(data.ArmorBlock));
            Assert.Contains("My Ship", store.List());
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void Exporter_BuildsRowsForSelectedSectionsAndCsv()
    {
        var data = new TestData();
        var all = new CubeBlockCollection(data.AllBlocks);
        var blueprint = ShipBlueprint.Create("Test", [(data.ArmorBlock, 6)], all, AssemblerEfficiency.x3).Value;

        var rows = RecipeReportExporter.BuildRows(blueprint, new ReportOptions(ReportSections.Components | ReportSections.Ores));

        Assert.Contains(rows, r => r.Section == "Components" && r.Quantity == 150);
        Assert.Contains(rows, r => r.Section.StartsWith("Ores") && r.Quantity == 1500 && r.QuantityWithYieldModules == 1061);
        Assert.DoesNotContain(rows, r => r.Section == "Ingots");

        var csv = RecipeReportExporter.ToCsv(rows);
        Assert.StartsWith("Section,Item,Quantity,QuantityWithYieldModules", csv);
        Assert.Contains("Components,Steel Plate,150,", csv);

        var json = RecipeReportExporter.ToJson("Test", rows);
        Assert.Contains("\"Steel Plate\"", json);
    }
}
