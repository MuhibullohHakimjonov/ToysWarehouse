namespace ToysWarehouse.Controller;

/// <summary>The only entry point the view uses to reach the application.</summary>
public interface IController
{
    /// <summary>Executes a command line. Expected errors are returned as failure responses.</summary>
    Response Execute(string? input);
}
