namespace SpaceEngineers.Data.Entities;

public abstract class BaseItem(Guid id, string typeId, string subTypeId, string displayName, string fileName) : Entity(id)
{
    public string TypeId { get; private init; } = typeId;
    public string SubTypeId { get; private init; } = subTypeId;
    public string DisplayName { get; private init; } = displayName;
    public string FileName { get; private init; } = fileName;

    public override string ToString()
    {
        return $"{TypeId}/{SubTypeId} : {DisplayName}";
    }
}