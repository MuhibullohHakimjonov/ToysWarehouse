namespace ToysWarehouse.Domain.Entities;

/// <summary>Base class of every product in the warehouse. Instances are immutable.</summary>
public abstract class Toy
{
    protected Toy(ToyBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        Id = Required(builder.Id, nameof(Id));
        Name = builder.Name ?? throw Missing(nameof(Name));
        Manufacturer = builder.Manufacturer ?? throw Missing(nameof(Manufacturer));
        Price = Required(builder.Price, nameof(Price));
        Quantity = builder.Quantity;
        MinimumAge = builder.MinimumAge;
    }

    public int Id { get; }

    public string Name { get; }

    public string Manufacturer { get; }

    public decimal Price { get; }

    public int Quantity { get; }

    public int MinimumAge { get; }

    public bool IsInStock => Quantity > 0;

    public decimal TotalValue => Price * Quantity;

    public abstract ToyCategory Category { get; }

    /// <summary>Characteristics that exist only in this toy's category.</summary>
    public abstract IReadOnlyList<ToyAttribute> Attributes { get; }

    public bool IsSuitableFor(int childAge) => childAge >= MinimumAge;

    public override string ToString() => $"{Category} #{Id} \"{Name}\"";

    protected static T Required<T>(T? value, string field) where T : struct =>
        value ?? throw Missing(field);

    protected static InvalidOperationException Missing(string field) =>
        new($"{field} is required to create a toy.");
}
