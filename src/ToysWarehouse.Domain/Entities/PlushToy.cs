namespace ToysWarehouse.Domain.Entities;

/// <summary>A soft toy.</summary>
public sealed class PlushToy : Toy
{
    private PlushToy(Builder builder) : base(builder)
    {
        Material = builder.Material ?? throw Missing(nameof(Material));
        HeightCm = Required(builder.HeightCm, nameof(HeightCm));
    }

    public string Material { get; }

    public int HeightCm { get; }

    public override ToyCategory Category => ToyCategory.Plush;

    public override IReadOnlyList<ToyAttribute> Attributes =>
    [
        new("Material", Material),
        new("Height", $"{HeightCm} cm")
    ];

    public sealed class Builder : ToyBuilder<PlushToy, Builder>
    {
        internal string? Material { get; private set; }

        internal int? HeightCm { get; private set; }

        public Builder WithMaterial(string material)
        {
            Material = Guard.NotBlank(material, nameof(Material));
            return this;
        }

        public Builder WithHeightCm(int heightCm)
        {
            HeightCm = Guard.Positive(heightCm, nameof(HeightCm));
            return this;
        }

        public override PlushToy Build() => new(this);
    }
}
