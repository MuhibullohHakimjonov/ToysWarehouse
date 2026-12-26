using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Mappers;

/// <summary>Converts a raw record into a domain entity.</summary>
public interface IToyMapper<out T> where T : Toy
{
    T Map(ToyRecord record);
}
