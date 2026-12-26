namespace ToysWarehouse.Domain.Criteria;

/// <summary>A reusable search condition that can be combined with others.</summary>
public interface IPredicate<in T>
{
    bool Test(T item);
}
