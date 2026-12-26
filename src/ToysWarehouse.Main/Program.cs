using ToysWarehouse.Dal;
using ToysWarehouse.Main.Config;

namespace ToysWarehouse.Main;

public static class Program
{
    private const int SuccessCode = 0;
    private const int FailureCode = 1;

    private static readonly string SettingsPath =
        Path.Combine(AppContext.BaseDirectory, "Resources", "app.properties");

    public static int Main()
    {
        try
        {
            using var startup = new Startup(ConfigurationManager.Load(SettingsPath));
            startup.CreateView(Console.In, Console.Out).Run();
            return SuccessCode;
        }
        catch (Exception exception) when (exception is ConfigurationException or DaoException)
        {
            Console.Error.WriteLine($"The application cannot start. {exception.Message}");
            return FailureCode;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"The application stopped because of an unexpected error: {exception.Message}");
            return FailureCode;
        }
    }
}
