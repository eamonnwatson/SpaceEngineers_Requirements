using SpaceEngineers.Data.Entities;
using SpaceEngineers.Data.Shared;

namespace SpaceEngineers.Tests;

internal sealed class TestData
{
    public PhysicalItem IronIngot { get; } = Item("Ingot", "Iron", "Iron Ingot");
    public PhysicalItem Gravel { get; } = Item("Ingot", "Stone", "Gravel");
    public PhysicalItem IronOre { get; } = Item("Ore", "Iron", "Iron Ore");
    public PhysicalItem StoneOre { get; } = Item("Ore", "Stone", "Stone");
    public PhysicalItem SteelPlate { get; } = Item("Component", "SteelPlate", "Steel Plate");

    public Blueprint SteelPlateBlueprint { get; }
    public Blueprint IronOreToIngot { get; }
    public Blueprint StoneOreToIngot { get; }

    public ProductionCubeBlock Assembler { get; }
    public ProductionCubeBlock Refinery { get; }
    public CubeBlock ArmorBlock { get; }

    public TestData()
    {
        SteelPlateBlueprint = Blueprint.Create(null, "BlueprintDefinition", "SteelPlate", "Steel Plate", "", 1);
        SteelPlateBlueprint.AddPrerequisite(21, IronIngot);
        SteelPlateBlueprint.AddResult(1, SteelPlate);

        IronOreToIngot = Blueprint.Create(null, "BlueprintDefinition", "IronOreToIngot", "Iron Ingot", "", 1);
        IronOreToIngot.AddPrerequisite(1, IronOre);
        IronOreToIngot.AddResult(0.7m, IronIngot);

        StoneOreToIngot = Blueprint.Create(null, "BlueprintDefinition", "StoneOreToIngot", "Stone", "", 1);
        StoneOreToIngot.AddPrerequisite(1, StoneOre);
        StoneOreToIngot.AddResult(0.05m, IronIngot);
        StoneOreToIngot.AddResult(0.9m, Gravel);

        Assembler = ProductionCubeBlock.Create(null, "Assembler", "LargeAssembler", "Assembler", "", true, CubeSize.LARGE, 10, 40, 0, 0);
        Assembler.AddBlueprint(SteelPlateBlueprint);

        Refinery = ProductionCubeBlock.Create(null, "Refinery", "LargeRefinery", "Refinery", "", true, CubeSize.LARGE, 10, 90, 1, 1);
        Refinery.AddBlueprint(IronOreToIngot);
        Refinery.AddBlueprint(StoneOreToIngot);

        ArmorBlock = CubeBlock.Create(null, "CubeBlock", "LargeBlockArmorBlock", "Light Armor Block", "", true, CubeSize.LARGE, 1, 1);
        ArmorBlock.AddComponent(25, SteelPlate);
    }

    public IEnumerable<CubeBlock> AllBlocks => [Assembler, Refinery, ArmorBlock];

    private static PhysicalItem Item(string typeId, string subTypeId, string displayName)
        => PhysicalItem.Create(null, typeId, subTypeId, displayName, "", 1, 1, true);
}
