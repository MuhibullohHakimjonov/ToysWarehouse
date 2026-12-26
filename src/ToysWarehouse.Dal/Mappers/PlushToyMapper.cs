using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

public sealed class PlushToyMapper : ToyMapper<PlushToy, PlushToy.Builder>
{
    protected override PlushToy.Builder AddSpecificFields(PlushToy.Builder builder, ToyRecord record) =>
        builder
            .WithMaterial(record.GetString("material"))
            .WithHeightCm(record.GetInt("heightCm"));
}
