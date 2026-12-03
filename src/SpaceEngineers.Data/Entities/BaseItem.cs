namespace SpaceEngineers.Data.Entities;

public abstract class BaseItem : Entity
{
    public string TypeId { get; private init; }
    public string SubTypeId { get; private init; }
    public string DisplayName { get; private init; }
    public string FileName { get; private init; }

    protected BaseItem(Guid id, string typeId, string subTypeId, string displayName, string fileName)
        : base(id)
    {
        TypeId = typeId;
        SubTypeId = subTypeId;
        DisplayName = displayName;
        FileName = fileName;
    }

    public override string ToString()
    {
        return $"{TypeId}/{SubTypeId} : {DisplayName}";
    }
}