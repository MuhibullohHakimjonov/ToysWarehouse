using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Service;

/// <summary>Toy data prepared for the upper layers.</summary>
public sealed record ToyDto(
    int Id,
    string Name,
    ToyCategory Category,
    string Manufacturer,
    decimal Price,
    int Quantity,
    int MinimumAge,
    IReadOnlyList<ToyAttribute> Attributes)
{
    public static ToyDto FromEntity(Toy toy) => new(
        toy.Id,
        toy.Name,
        toy.Category,
        toy.Manufacturer,
        toy.Price,
        toy.Quantity,
        toy.MinimumAge,
        toy.Attributes);
}
