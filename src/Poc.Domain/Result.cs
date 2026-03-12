namespace Poc.Domain;

public class Result<T>
{
    public T? Data { get; }
    public bool IsSuccess { get; }
    public string? Message { get; }
    public string? Error { get; }

    private Result(T? data, bool isSuccess, string? message, string? error)
    {
        Data = data;
        IsSuccess = isSuccess;
        Message = message;
        Error = error;
    }

    public static Result<T> Success(T data, string? message = null)
        => new(data, true, message, null);

    public static Result<T> Failure(string error, string? message = null)
        => new(default, false, message, error);
}
