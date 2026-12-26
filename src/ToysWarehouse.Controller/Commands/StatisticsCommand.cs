using System.Globalization;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Shows how many products are in stock and what they are worth.</summary>
public sealed class StatisticsCommand : ICommand
{
    private static readonly TableColumn[] Columns =
    [
        new("Category"),
        new("Products", IsNumeric: true),
        new("Units", IsNumeric: true),
        new("Value, USD", IsNumeric: true)
    ];

    private readonly IToyService _service;

    public StatisticsCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "stats";

    public CommandHelp Help { get; } = new("stats", "Show stock totals by category");

    public Response Execute(Request request)
    {
        IReadOnlyList<CategoryStatistics> statistics = _service.GetStatistics();
        List<IReadOnlyList<string>> rows = statistics
            .Select(item => ToRow(item.Category.ToString(), item.ProductCount, item.UnitCount, item.TotalValue))
            .ToList();
        rows.Add(ToRow(
            "Total",
            statistics.Sum(item => item.ProductCount),
            statistics.Sum(item => item.UnitCount),
            statistics.Sum(item => item.TotalValue)));
        return Response.Success("Stock totals by category.", new ResponseTable(Columns, rows));
    }

    private static IReadOnlyList<string> ToRow(string title, int productCount, int unitCount, decimal totalValue) =>
    [
        title,
        productCount.ToString(CultureInfo.InvariantCulture),
        unitCount.ToString(CultureInfo.InvariantCulture),
        totalValue.ToString("F2", CultureInfo.InvariantCulture)
    ];
}
