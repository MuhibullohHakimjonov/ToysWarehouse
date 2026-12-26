using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

public sealed class ToyRobotMapper : ToyMapper<ToyRobot, ToyRobot.Builder>
{
    protected override ToyRobot.Builder AddSpecificFields(ToyRobot.Builder builder, ToyRecord record) =>
        builder
            .WithFunctionCount(record.GetInt("functionCount"))
            .WithBatteryCount(record.GetInt("batteryCount"));
}
