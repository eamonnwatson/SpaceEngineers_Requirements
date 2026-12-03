using SpaceEngineers.Parser.Mapper;
using SpaceEngineers.Parser.Models;
using Entities = SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Tests;

public class SbcMapperTests
{
    private static readonly Entities.PhysicalItem SteelPlate = Entities.PhysicalItem.Create("Component", "SteelPlate", "Steel Plate", "", 1, 1, true);
    private static readonly Entities.PhysicalItem Computer = Entities.PhysicalItem.Create("Component", "Computer", "Computer", "", 1, 1, true);

    [Fact]
    public void MapCubeBlocks_FlagsOnlyTheIntendedCriticalComponent()
    {
        var cb = new CubeBlock { TypeId = "CubeBlock", SubtypeId = "Test", CubeSize = "Large" };
        cb.Components.Add(new ComponentItem { Subtype = "SteelPlate", Count = 5 });
        cb.Components.Add(new ComponentItem { Subtype = "Computer", Count = 1 });
        cb.Components.Add(new ComponentItem { Subtype = "SteelPlate", Count = 10 });
        cb.CriticalComponent = new ComponentItem { Subtype = "SteelPlate", Count = 0 };
        var data = new SBCData { CubeBlocks = [cb] };

        var mapper = new SbcMapper();
        var block = Assert.Single(mapper.MapCubeBlocks(data, [SteelPlate, Computer], []));

        Assert.Same(block.Components[0], block.CriticalComponent);
        Assert.Single(block.Components, c => c.IsCritical);
        Assert.Equal(0, cb.CriticalComponent.Count);
    }

    [Fact]
    public void MapCubeBlocks_UsesCriticalComponentCountAsOccurrenceIndex()
    {
        var cb = new CubeBlock { TypeId = "CubeBlock", SubtypeId = "Test", CubeSize = "Small" };
        cb.Components.Add(new ComponentItem { Subtype = "SteelPlate", Count = 5 });
        cb.Components.Add(new ComponentItem { Subtype = "Computer", Count = 1 });
        cb.Components.Add(new ComponentItem { Subtype = "SteelPlate", Count = 10 });
        cb.CriticalComponent = new ComponentItem { Subtype = "SteelPlate", Count = 1 };
        var data = new SBCData { CubeBlocks = [cb] };

        var block = Assert.Single(new SbcMapper().MapCubeBlocks(data, [SteelPlate, Computer], []));

        Assert.Same(block.Components[2], block.CriticalComponent);
        Assert.Single(block.Components, c => c.IsCritical);
        Assert.Equal(Data.Shared.CubeSize.SMALL, block.CubeSize);
    }

    [Fact]
    public void MapCubeBlocks_AttachesBlueprintsFromBlueprintClasses()
    {
        var bp = Entities.Blueprint.Create("BlueprintDefinition", "SteelPlate", "", "", 1);
        var other = Entities.Blueprint.Create("BlueprintDefinition", "Other", "", "", 1);
        var cb = new CubeBlock { TypeId = "Assembler", SubtypeId = "A", CubeSize = "Large" };
        cb.BlueprintClasses.Add(new BlueprintClassItem { Class = "Components" });
        var data = new SBCData
        {
            CubeBlocks = [cb],
            BlueprintClassEntries = [new BlueprintClassEntry { Class = "components", BlueprintSubtypeId = "SteelPlate" }]
        };

        var block = Assert.IsType<Entities.ProductionCubeBlock>(Assert.Single(new SbcMapper().MapCubeBlocks(data, [], [bp, other])));

        Assert.Same(bp, Assert.Single(block.Blueprints));
    }

    [Fact]
    public void MapBlueprints_ResolvesPrerequisitesAndResults()
    {
        var model = new Blueprint { TypeId = "BlueprintDefinition", SubtypeId = "SteelPlate" };
        model.Prerequisites.Add(new BlueprintItem { TypeId = "Component", SubtypeId = "Computer", Amount = 2 });
        model.Result = new BlueprintItem { TypeId = "Component", SubtypeId = "SteelPlate", Amount = 1 };

        var bp = Assert.Single(new SbcMapper().MapBlueprints([model], [SteelPlate, Computer]));

        Assert.Same(Computer, Assert.Single(bp.Prerequisites).Component);
        Assert.Same(SteelPlate, Assert.Single(bp.Results).Component);
    }
}
