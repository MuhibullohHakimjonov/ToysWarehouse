using ToysWarehouse.Controller.Commands;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller;

public sealed class ControllerFactory : IControllerFactory
{
    private readonly IToyServiceFactory _serviceFactory;

    public ControllerFactory(IToyServiceFactory serviceFactory)
    {
        ArgumentNullException.ThrowIfNull(serviceFactory);
        _serviceFactory = serviceFactory;
    }

    public IController Create() => new Controller(new CommandProvider(_serviceFactory.Create()));
}
