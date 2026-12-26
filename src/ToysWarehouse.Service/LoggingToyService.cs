using System.Diagnostics;
using System.Globalization;

namespace ToysWarehouse.Service;

/// <summary>Decorator that logs every call, keeping the business logic free of logging code.</summary>
public sealed class LoggingToyService : IToyService
{
    private readonly IToyService _inner;
    private readonly TextWriter _log;

    public LoggingToyService(IToyService inner, TextWriter log)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(log);
        _inner = inner;
        _log = log;
    }

    public IReadOnlyList<ToyDto> Search(SearchCriteria criteria, SortOrder sortOrder) =>
        Log(nameof(Search), () => _inner.Search(criteria, sortOrder), toys => $"{toys.Count} found");

    public ToyDto? FindById(int id) =>
        Log($"{nameof(FindById)}({id})", () => _inner.FindById(id), toy => toy is null ? "not found" : "found");

    public IReadOnlyList<CategoryStatistics> GetStatistics() =>
        Log(nameof(GetStatistics), _inner.GetStatistics, statistics => $"{statistics.Count} categories");

    public int Refresh() =>
        Log(nameof(Refresh), _inner.Refresh, count => $"{count} loaded");

    private T Log<T>(string operation, Func<T> call, Func<T, string> describe)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            T result = call();
            Write("INFO", $"{operation}: {describe(result)} in {stopwatch.ElapsedMilliseconds} ms");
            return result;
        }
        catch (ServiceException exception)
        {
            Write("ERROR", $"{operation}: {exception.Message}");
            throw;
        }
    }

    private void Write(string level, string message)
    {
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        _log.WriteLine($"{time} {level} {message}");
    }
}
