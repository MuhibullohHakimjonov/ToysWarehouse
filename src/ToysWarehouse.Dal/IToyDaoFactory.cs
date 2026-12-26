using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal;

public interface IToyDaoFactory
{
    IToyDao GetDao(ToyCategory category);

    IReadOnlyCollection<IToyDao> GetAllDaos();
}
