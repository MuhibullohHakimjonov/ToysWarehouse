using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

/// <summary>Fills the common fields and leaves the category-specific ones to subclasses.</summary>
public abstract class ToyMapper<TToy, TBuilder> : IToyMapper<TToy>
    where TToy : Toy
    where TBuilder : ToyBuilder<TToy, TBuilder>, new()
{
    public TToy Map(ToyRecord record)
    {
        TBuilder builder = new TBuilder()
            .WithId(record.GetInt("id"))
            .WithName(record.GetString("name"))
            .WithManufacturer(record.GetString("manufacturer"))
            .WithPrice(record.GetDecimal("price"))
            .WithQuantity(record.GetInt("quantity"))
            .WithMinimumAge(record.GetInt("minimumAge"));

        return AddSpecificFields(builder, record).Build();
    }

    protected abstract TBuilder AddSpecificFields(TBuilder builder, ToyRecord record);
}
