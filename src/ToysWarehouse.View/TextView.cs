using ToysWarehouse.Controller;

namespace ToysWarehouse.View;

/// <summary>Dialog shared by all text views. Subclasses decide how a table looks.</summary>
public abstract class TextView : IView
{
    private const string MenuCommand = "help";
    private const string Prompt = "> ";

    private readonly IController _controller;
    private readonly ApplicationInfo _info;
    private readonly TextReader _input;

    protected TextView(IController controller, ApplicationInfo info, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        _controller = controller;
        _info = info;
        _input = input;
        Output = output;
    }

    protected TextWriter Output { get; }

    public void Run()
    {
        ShowApplicationInfo();
        Show(_controller.Execute(MenuCommand));

        bool isRunning = true;
        while (isRunning)
        {
            Output.WriteLine();
            Output.Write(Prompt);
            string? line = _input.ReadLine();
            isRunning = line is not null && Process(line);
        }
    }

    protected abstract void ShowTable(ResponseTable table);

    /// <returns><c>false</c> when the user asked to leave.</returns>
    private bool Process(string line)
    {
        Response response = _controller.Execute(line);
        Show(response);
        return !response.IsExit;
    }

    private void ShowApplicationInfo()
    {
        Output.WriteLine($"{_info.Name}, version {_info.Version}, created {_info.CreationDate}");
        Output.WriteLine($"Developer: {_info.DeveloperName}, {_info.DeveloperEmail}");
        Output.WriteLine();
    }

    private void Show(Response response)
    {
        if (response.Table is not null)
        {
            ShowTable(response.Table);
        }

        Output.WriteLine(response.IsSuccess ? response.Message : $"Error: {response.Message}");
    }
}
