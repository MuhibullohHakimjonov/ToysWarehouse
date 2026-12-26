namespace ToysWarehouse.Domain.Entities;

/// <summary>A toy that needs batteries, whatever its category.</summary>
public interface IBatteryPowered
{
    int BatteryCount { get; }
}
