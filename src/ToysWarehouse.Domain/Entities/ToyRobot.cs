namespace ToysWarehouse.Domain.Entities;

/// <summary>An interactive electronic robot.</summary>
public sealed class ToyRobot : Toy, IBatteryPowered
{
    private ToyRobot(Builder builder) : base(builder)
    {
        FunctionCount = Required(builder.FunctionCount, nameof(FunctionCount));
        BatteryCount = Required(builder.BatteryCount, nameof(BatteryCount));
    }

    public int FunctionCount { get; }

    public int BatteryCount { get; }

    public override ToyCategory Category => ToyCategory.Robot;

    public override IReadOnlyList<ToyAttribute> Attributes =>
    [
        new("Functions", FunctionCount.ToString()),
        new("Batteries", BatteryCount.ToString())
    ];

    public sealed class Builder : ToyBuilder<ToyRobot, Builder>
    {
        internal int? FunctionCount { get; private set; }

        internal int? BatteryCount { get; private set; }

        public Builder WithFunctionCount(int functionCount)
        {
            FunctionCount = Guard.Positive(functionCount, nameof(FunctionCount));
            return this;
        }

        public Builder WithBatteryCount(int batteryCount)
        {
            BatteryCount = Guard.Positive(batteryCount, nameof(BatteryCount));
            return this;
        }

        public override ToyRobot Build() => new(this);
    }
}
