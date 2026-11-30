using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities.Blueprints;

namespace SpaceEngineers.Tests;

public class CubeBlockCollectionTests
{
    [Fact]
    public void FindBlueprintCubeBlocks_MatchesWithAndWithoutObjectBuilderPrefix()
    {
        var data = new TestData();
        var collection = new CubeBlockCollection(data.AllBlocks);

        var result = collection.FindBlueprintCubeBlocks(
        [
            new BlueprintCubeBlock("Large", "MyObjectBuilder_CubeBlock", "LargeBlockArmorBlock"),
            new BlueprintCubeBlock("large", "CubeBlock", "LargeBlockArmorBlock"),
            new BlueprintCubeBlock("Small", "CubeBlock", "LargeBlockArmorBlock"),
            new BlueprintCubeBlock("Large", "CubeBlock", "Missing"),
        ]);

        Assert.Equal(2, result.Found.Count);
        Assert.All(result.Found, b => Assert.Same(data.ArmorBlock, b));
        Assert.Equal(2, result.NotFound.Count());
    }

    [Fact]
    public void GetComponents_SumsQuantitiesAcrossBlocks()
    {
        var data = new TestData();
        var collection = new CubeBlockCollection([data.ArmorBlock, data.ArmorBlock]);

        var components = collection.GetComponents().ToList();

        var single = Assert.Single(components);
        Assert.Same(data.SteelPlate, single.Component);
        Assert.Equal(50, single.Quantity);
    }

    [Fact]
    public void GetProductionCubeBlocks_ReturnsOnlyProductionBlocks()
    {
        var data = new TestData();
        var collection = new CubeBlockCollection(data.AllBlocks);

        Assert.Equal(2, collection.GetProductionCubeBlocks().Count());
    }
}
