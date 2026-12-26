using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

public sealed class BoardGameMapper : ToyMapper<BoardGame, BoardGame.Builder>
{
    protected override BoardGame.Builder AddSpecificFields(BoardGame.Builder builder, ToyRecord record) =>
        builder
            .WithMinPlayers(record.GetInt("minPlayers"))
            .WithMaxPlayers(record.GetInt("maxPlayers"))
            .WithDurationMinutes(record.GetInt("durationMinutes"));
}
