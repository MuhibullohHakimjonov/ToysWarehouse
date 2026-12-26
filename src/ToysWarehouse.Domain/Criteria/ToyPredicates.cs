using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Domain.Criteria;

/// <summary>Ready-made search conditions for toys.</summary>
public static class ToyPredicates
{
    public static IPredicate<Toy> Any() => new LambdaPredicate<Toy>(_ => true);

    public static IPredicate<Toy> HasId(int id) => new LambdaPredicate<Toy>(toy => toy.Id == id);

    public static IPredicate<Toy> NameContains(string text) =>
        new LambdaPredicate<Toy>(toy => toy.Name.Contains(text, StringComparison.OrdinalIgnoreCase));

    public static IPredicate<Toy> ManufacturerContains(string text) =>
        new LambdaPredicate<Toy>(toy => toy.Manufacturer.Contains(text, StringComparison.OrdinalIgnoreCase));

    public static IPredicate<Toy> PriceIn(Range<decimal> range) =>
        new LambdaPredicate<Toy>(toy => range.Contains(toy.Price));

    public static IPredicate<Toy> QuantityIn(Range<int> range) =>
        new LambdaPredicate<Toy>(toy => range.Contains(toy.Quantity));

    public static IPredicate<Toy> SuitableForAge(int childAge) =>
        new LambdaPredicate<Toy>(toy => toy.IsSuitableFor(childAge));

    public static IPredicate<Toy> InStock() => new LambdaPredicate<Toy>(toy => toy.IsInStock);

    public static IPredicate<Toy> BatteryPowered() => new LambdaPredicate<Toy>(toy => toy is IBatteryPowered);
}
