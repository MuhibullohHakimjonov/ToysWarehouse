using ToysWarehouse.Controller;
using ToysWarehouse.Dal;
using ToysWarehouse.Main.Config;
using ToysWarehouse.Service;
using ToysWarehouse.View;

namespace ToysWarehouse.Main;

/// <summary>Connects the layers according to the configuration.</summary>
public sealed class Startup : IDisposable
{
    private readonly AppConfiguration _configuration;
    private readonly TextWriter? _log;

    public Startup(AppConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _configuration = configuration;
        _log = configuration.LogFile is null ? null : OpenLog(configuration.LogFile);
    }

    public IView CreateView(TextReader input, TextWriter output)
    {
        IToyDaoFactory daoFactory = new ToyDaoFactory(_configuration.Dao);
        IToyServiceFactory serviceFactory = new ToyServiceFactory(daoFactory, _log);
        IControllerFactory controllerFactory = new ControllerFactory(serviceFactory);
        IViewFactory viewFactory = new ViewFactory(controllerFactory, _configuration.Info, input, output);
        return viewFactory.Create(_configuration.View);
    }

    public void Dispose() => _log?.Dispose();

    private static TextWriter OpenLog(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
            var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            return new StreamWriter(stream) { AutoFlush = true };
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ConfigurationException($"Cannot open the log file: {exception.Message}", exception);
        }
    }
}
