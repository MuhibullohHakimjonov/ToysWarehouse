namespace ToysWarehouse.Dal;

/// <summary>Signals that inventory data could not be read.</summary>
public class DaoException : Exception
{
    public DaoException(string message) : base(message)
    {
    }

    public DaoException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
