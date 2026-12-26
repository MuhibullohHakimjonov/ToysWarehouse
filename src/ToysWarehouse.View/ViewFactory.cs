using ToysWarehouse.Controller;

namespace ToysWarehouse.View;

public sealed class ViewFactory : IViewFactory
{
    private readonly IControllerFactory _controllerFactory;
    private readonly ApplicationInfo _info;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ViewFactory(IControllerFactory controllerFactory, ApplicationInfo info, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(controllerFactory);
        _controllerFactory = controllerFactory;
        _info = info;
        _input = input;
        _output = output;
    }

    public IView Create(ViewType type) => type switch
    {
        ViewType.Console => new ConsoleView(_controllerFactory.Create(), _info, _input, _output),
        ViewType.Plain => new PlainView(_controllerFactory.Create(), _info, _input, _output),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "This view type is not supported.")
    };
}
