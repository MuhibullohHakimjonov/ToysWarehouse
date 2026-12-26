namespace ToysWarehouse.View;

public interface IViewFactory
{
    IView Create(ViewType type);
}
