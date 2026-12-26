namespace ToysWarehouse.Domain.Entities;

/// <summary>A set of parts for building models.</summary>
public sealed class ConstructionSet : Toy
{
    private ConstructionSet(Builder builder) : base(builder)
    {
        PieceCount = Required(builder.PieceCount, nameof(PieceCount));
        Theme = builder.Theme ?? throw Missing(nameof(Theme));
    }

    public int PieceCount { get; }

    public string Theme { get; }

    public override ToyCategory Category => ToyCategory.Construction;

    public override IReadOnlyList<ToyAttribute> Attributes =>
    [
        new("Pieces", PieceCount.ToString()),
        new("Theme", Theme)
    ];

    public sealed class Builder : ToyBuilder<ConstructionSet, Builder>
    {
        internal int? PieceCount { get; private set; }

        internal string? Theme { get; private set; }

        public Builder WithPieceCount(int pieceCount)
        {
            PieceCount = Guard.Positive(pieceCount, nameof(PieceCount));
            return this;
        }

        public Builder WithTheme(string theme)
        {
            Theme = Guard.NotBlank(theme, nameof(Theme));
            return this;
        }

        public override ConstructionSet Build() => new(this);
    }
}
