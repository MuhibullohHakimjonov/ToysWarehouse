namespace ToysWarehouse.Domain.Entities;

/// <summary>A tabletop game for several players.</summary>
public sealed class BoardGame : Toy
{
    private BoardGame(Builder builder) : base(builder)
    {
        MinPlayers = Required(builder.MinPlayers, nameof(MinPlayers));
        MaxPlayers = Required(builder.MaxPlayers, nameof(MaxPlayers));
        DurationMinutes = Required(builder.DurationMinutes, nameof(DurationMinutes));

        if (MaxPlayers < MinPlayers)
        {
            throw new InvalidOperationException(
                $"MaxPlayers ({MaxPlayers}) must not be less than MinPlayers ({MinPlayers}).");
        }
    }

    public int MinPlayers { get; }

    public int MaxPlayers { get; }

    public int DurationMinutes { get; }

    public override ToyCategory Category => ToyCategory.BoardGame;

    public override IReadOnlyList<ToyAttribute> Attributes =>
    [
        new("Players", $"{MinPlayers}-{MaxPlayers}"),
        new("Duration", $"{DurationMinutes} min")
    ];

    public sealed class Builder : ToyBuilder<BoardGame, Builder>
    {
        internal int? MinPlayers { get; private set; }

        internal int? MaxPlayers { get; private set; }

        internal int? DurationMinutes { get; private set; }

        public Builder WithMinPlayers(int minPlayers)
        {
            MinPlayers = Guard.Positive(minPlayers, nameof(MinPlayers));
            return this;
        }

        public Builder WithMaxPlayers(int maxPlayers)
        {
            MaxPlayers = Guard.Positive(maxPlayers, nameof(MaxPlayers));
            return this;
        }

        public Builder WithDurationMinutes(int durationMinutes)
        {
            DurationMinutes = Guard.Positive(durationMinutes, nameof(DurationMinutes));
            return this;
        }

        public override BoardGame Build() => new(this);
    }
}
