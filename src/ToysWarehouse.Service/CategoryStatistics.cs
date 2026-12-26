using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Service;

/// <summary>Stock summary of one category.</summary>
public sealed record CategoryStatistics(ToyCategory Category, int ProductCount, int UnitCount, decimal TotalValue);
