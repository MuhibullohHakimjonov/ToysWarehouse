using ToysWarehouse.Controller.Parsing;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>A shortcut for searching by price, cheapest first.</summary>
public sealed class PriceCommand : ICommand
{
    private const string ParameterName = "price";

    private readonly IToyService _service;

    public PriceCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "price";

    public CommandHelp Help { get; } = new(
        "price MIN MAX",
        "Quick search by price, cheapest first",
        "Example: price 10 25.50");

    public Response Execute(Request request)
    {
        if (request.Parameters.Count != 2)
        {
            throw new CommandException($"Two prices are required. Usage: {Help.Usage}");
        }

        decimal min = ValueParser.ParseDecimal(request.Parameters[0], ParameterName);
        decimal max = ValueParser.ParseDecimal(request.Parameters[1], ParameterName);
        var criteria = new SearchCriteria
        {
            Price = ValueParser.CreateRange<decimal>(min, max, ParameterName)
        };
        return ToyListResponse.Create(_service.Search(criteria, new SortOrder(SortField.Price)));
    }
}
