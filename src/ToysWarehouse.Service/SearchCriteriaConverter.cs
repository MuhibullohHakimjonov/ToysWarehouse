using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Service;

/// <summary>Combines search parameters into a single predicate.</summary>
internal static class SearchCriteriaConverter
{
    public static IPredicate<Toy> ToPredicate(SearchCriteria criteria)
    {
        IPredicate<Toy> result = ToyPredicates.Any();

        if (criteria.Names.Count > 0)
        {
            result = result.And(AnyOf(criteria.Names, ToyPredicates.NameContains));
        }

        if (criteria.Manufacturers.Count > 0)
        {
            result = result.And(AnyOf(criteria.Manufacturers, ToyPredicates.ManufacturerContains));
        }

        foreach (string text in criteria.Excluded)
        {
            result = result.And(ToyPredicates.NameContains(text).Or(ToyPredicates.ManufacturerContains(text)).Not());
        }

        if (criteria.Price is not null)
        {
            result = result.And(ToyPredicates.PriceIn(criteria.Price));
        }

        if (criteria.Quantity is not null)
        {
            result = result.And(ToyPredicates.QuantityIn(criteria.Quantity));
        }

        if (criteria.ChildAge is { } childAge)
        {
            result = result.And(ToyPredicates.SuitableForAge(childAge));
        }

        if (criteria.IsInStock is { } isInStock)
        {
            result = result.And(Expect(ToyPredicates.InStock(), isInStock));
        }

        if (criteria.IsBatteryPowered is { } isBatteryPowered)
        {
            result = result.And(Expect(ToyPredicates.BatteryPowered(), isBatteryPowered));
        }

        return result;
    }

    private static IPredicate<Toy> AnyOf(IEnumerable<string> texts, Func<string, IPredicate<Toy>> toPredicate) =>
        texts.Select(toPredicate).Aggregate((left, right) => left.Or(right));

    private static IPredicate<Toy> Expect(IPredicate<Toy> predicate, bool expected) =>
        expected ? predicate : predicate.Not();
}
