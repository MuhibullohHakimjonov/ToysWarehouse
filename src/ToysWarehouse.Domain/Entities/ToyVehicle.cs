namespace ToysWarehouse.Domain.Entities;

/// <summary>A remote-controlled car, boat or aircraft.</summary>
public sealed class ToyVehicle : Toy, IBatteryPowered
{
    private ToyVehicle(Builder builder) : base(builder)
    {
        Scale = builder.Scale ?? throw Missing(nameof(Scale));
        MaxSpeedKmh = Required(builder.MaxSpeedKmh, nameof(MaxSpeedKmh));
        BatteryCount = Required(builder.BatteryCount, nameof(BatteryCount));
    }

    public string Scale { get; }

    public int MaxSpeedKmh { get; }

    public int BatteryCount { get; }

    public override ToyCategory Category => ToyCategory.Vehicle;

    public override IReadOnlyList<ToyAttribute> Attributes =>
    [
        new("Scale", Scale),
        new("Max speed", $"{MaxSpeedKmh} km/h"),
        new("Batteries", BatteryCount.ToString())
    ];

    public sealed class Builder : ToyBuilder<ToyVehicle, Builder>
    {
        internal string? Scale { get; private set; }

        internal int? MaxSpeedKmh { get; private set; }

        internal int? BatteryCount { get; private set; }

        public Builder WithScale(string scale)
        {
            Scale = Guard.NotBlank(scale, nameof(Scale));
            return this;
        }

        public Builder WithMaxSpeedKmh(int maxSpeedKmh)
        {
            MaxSpeedKmh = Guard.Positive(maxSpeedKmh, nameof(MaxSpeedKmh));
            return this;
        }

        public Builder WithBatteryCount(int batteryCount)
        {
            BatteryCount = Guard.Positive(batteryCount, nameof(BatteryCount));
            return this;
        }

        public override ToyVehicle Build() => new(this);
    }
}
