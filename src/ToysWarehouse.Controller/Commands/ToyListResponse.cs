using System.Globalization;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Creates the response shared by all commands that return a list of toys.</summary>
internal static class ToyListResponse
{
    private static readonly TableColumn[] Columns =
    [
        new("ID", IsNumeric: true),
        new("Name"),
        new("Category"),
        new("Manufacturer"),
        new("Price, USD", IsNumeric: true),
        new("Quantity", IsNumeric: true),
        new("Age", IsNumeric: true)
    ];

    public static Response Create(IReadOnlyList<ToyDto> toys) =>
        toys.Count == 0
            ? Response.Success("No products were found.")
            : Response.Success($"Products found: {toys.Count}.", new ResponseTable(Columns, toys.Select(ToRow).ToList()));

    private static IReadOnlyList<string> ToRow(ToyDto toy) =>
    [
        toy.Id.ToString(CultureInfo.InvariantCulture),
        toy.Name,
        toy.Category.ToString(),
        toy.Manufacturer,
        toy.Price.ToString("F2", CultureInfo.InvariantCulture),
        toy.Quantity.ToString(CultureInfo.InvariantCulture),
        $"{toy.MinimumAge}+"
    ];
}
