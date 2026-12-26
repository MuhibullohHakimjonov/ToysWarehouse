using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

public sealed class ToyVehicleMapper : ToyMapper<ToyVehicle, ToyVehicle.Builder>
{
    protected override ToyVehicle.Builder AddSpecificFields(ToyVehicle.Builder builder, ToyRecord record) =>
        builder
            .WithScale(record.GetString("scale"))
            .WithMaxSpeedKmh(record.GetInt("maxSpeedKmh"))
            .WithBatteryCount(record.GetInt("batteryCount"));
}
