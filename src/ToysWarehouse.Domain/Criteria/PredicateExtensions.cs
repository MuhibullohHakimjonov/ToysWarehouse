namespace ToysWarehouse.Domain.Criteria;

/// <summary>Logical operators for predicates.</summary>
public static class PredicateExtensions
{
    public static IPredicate<T> And<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new LambdaPredicate<T>(item => left.Test(item) && right.Test(item));

    public static IPredicate<T> Or<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new LambdaPredicate<T>(item => left.Test(item) || right.Test(item));

    public static IPredicate<T> Not<T>(this IPredicate<T> predicate) =>
        new LambdaPredicate<T>(item => !predicate.Test(item));
}
