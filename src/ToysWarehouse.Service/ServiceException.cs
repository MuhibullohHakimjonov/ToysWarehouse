namespace ToysWarehouse.Service;

/// <summary>Signals that a business operation could not be completed.</summary>
public class ServiceException : Exception
{
    public ServiceException(string message) : base(message)
    {
    }

    public ServiceException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
