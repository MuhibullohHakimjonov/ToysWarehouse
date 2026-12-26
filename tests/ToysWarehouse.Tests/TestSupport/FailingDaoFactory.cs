using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Tests.TestSupport;

/// <summary>Imitates an unavailable data source.</summary>
internal sealed class FailingDaoFactory : IToyDaoFactory
{
    public const string Message = "The disk is on fire.";

    public IToyDao GetDao(ToyCategory category) => throw new DaoException(Message);

    public IReadOnlyCollection<IToyDao> GetAllDaos() => throw new DaoException(Message);
}
