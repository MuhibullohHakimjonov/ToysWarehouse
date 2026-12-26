using ToysWarehouse.Dal;

namespace ToysWarehouse.Service;

/// <summary>Creates the service and wraps it in a logger when a log is supplied.</summary>
public sealed class ToyServiceFactory : IToyServiceFactory
{
    private readonly IToyDaoFactory _daoFactory;
    private readonly TextWriter? _log;

    public ToyServiceFactory(IToyDaoFactory daoFactory, TextWriter? log = null)
    {
        ArgumentNullException.ThrowIfNull(daoFactory);
        _daoFactory = daoFactory;
        _log = log;
    }

    public IToyService Create()
    {
        IToyService service = new ToyService(_daoFactory);
        return _log is null ? service : new LoggingToyService(service, _log);
    }
}
