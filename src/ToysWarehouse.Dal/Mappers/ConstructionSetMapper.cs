using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

public sealed class ConstructionSetMapper : ToyMapper<ConstructionSet, ConstructionSet.Builder>
{
    protected override ConstructionSet.Builder AddSpecificFields(ConstructionSet.Builder builder, ToyRecord record) =>
        builder
            .WithPieceCount(record.GetInt("pieceCount"))
            .WithTheme(record.GetString("theme"));
}
