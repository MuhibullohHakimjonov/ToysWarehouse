namespace ToysWarehouse.Controller;

/// <summary>The result of a request in a form that any view can display.</summary>
public sealed record Response
{
    private Response(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public bool IsSuccess { get; }

    public string Message { get; }

    public ResponseTable? Table { get; private init; }

    /// <summary>Whether the application must stop after showing this response.</summary>
    public bool IsExit { get; private init; }

    public static Response Success(string message, ResponseTable? table = null) =>
        new(true, message) { Table = table };

    public static Response Failure(string message) => new(false, message);

    public static Response Exit(string message) => new(true, message) { IsExit = true };
}
