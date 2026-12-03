namespace SpaceEngineers.Data.Entities;

public class BlockCategory : Entity
{
    public string Name { get; private init; }
    public string DisplayName { get; private init; }

    private BlockCategory(Guid id, string name, string displayName)
        : base(id)
    {
        Name = name;
        DisplayName = displayName;
    }

    public static BlockCategory Create(string name, string displayName)
    {
        return new BlockCategory(Guid.NewGuid(), name, displayName);
    }
}
