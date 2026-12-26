namespace ToysWarehouse.Domain.Entities;

/// <summary>Holds the values common to all toys while an entity is being built.</summary>
public abstract class ToyBuilder
{
    internal int? Id { get; private protected set; }

    internal string? Name { get; private protected set; }

    internal string? Manufacturer { get; private protected set; }

    internal decimal? Price { get; private protected set; }

    internal int Quantity { get; private protected set; }

    internal int MinimumAge { get; private protected set; }
}

/// <summary>
/// Fluent part of the builder. <typeparamref name="TBuilder"/> is the concrete builder,
/// so common setters can be chained with category-specific ones.
/// </summary>
public abstract class ToyBuilder<TToy, TBuilder> : ToyBuilder
    where TToy : Toy
    where TBuilder : ToyBuilder<TToy, TBuilder>
{
    public TBuilder WithId(int id)
    {
        Id = Guard.Positive(id, nameof(Id));
        return Self;
    }

    public TBuilder WithName(string name)
    {
        Name = Guard.NotBlank(name, nameof(Name));
        return Self;
    }

    public TBuilder WithManufacturer(string manufacturer)
    {
        Manufacturer = Guard.NotBlank(manufacturer, nameof(Manufacturer));
        return Self;
    }

    public TBuilder WithPrice(decimal price)
    {
        Price = Guard.Positive(price, nameof(Price));
        return Self;
    }

    public TBuilder WithQuantity(int quantity)
    {
        Quantity = Guard.NotNegative(quantity, nameof(Quantity));
        return Self;
    }

    public TBuilder WithMinimumAge(int minimumAge)
    {
        MinimumAge = Guard.NotNegative(minimumAge, nameof(MinimumAge));
        return Self;
    }

    public abstract TToy Build();

    private TBuilder Self => (TBuilder)this;
}
