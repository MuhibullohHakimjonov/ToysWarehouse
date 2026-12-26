namespace ToysWarehouse.Service;

public sealed record SortOrder(SortField Field, bool IsDescending = false)
{
    public static SortOrder Default { get; } = new(SortField.Id);
}
