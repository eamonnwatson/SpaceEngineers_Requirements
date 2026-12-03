namespace SpaceEngineers.Data.Entities;

public class PhysicalItemListItem : Entity
{
    public decimal Quantity { get; private init; }
    public PhysicalItem Component { get; private init; } = default!;
    public bool IsCritical { get; private init; }

    private PhysicalItemListItem(Guid id, decimal quantity, bool isCritical)
        : base(id)
    {
        Quantity = quantity;
        IsCritical = isCritical;
    }

    public static PhysicalItemListItem Create(decimal quantity, PhysicalItem item, bool isCritical = false)
    {
        return new PhysicalItemListItem(Guid.NewGuid(), quantity, isCritical) { Component = item };
    }

    public override string ToString()
    {
        return $"{Quantity} - {Component}";
    }
};