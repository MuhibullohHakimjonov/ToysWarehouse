namespace ToysWarehouse.Domain.Criteria;

/// <summary>Turns a lambda expression into an <see cref="IPredicate{T}"/>.</summary>
public sealed class LambdaPredicate<T> : IPredicate<T>
{
    private readonly Func<T, bool> _condition;

    public LambdaPredicate(Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        _condition = condition;
    }

    public bool Test(T item) => _condition(item);
}
