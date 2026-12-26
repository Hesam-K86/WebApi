namespace QuestionHub.Application.Models;

public enum OperationStatus
{
    Success,
    NotFound,
    Forbidden,
    Conflict,
    InvalidInput
}

public sealed class OperationResult<T>
{
    public OperationStatus Status { get; }
    public T? Data { get; }
    public string? ErrorMessage { get; }

    private OperationResult(
        OperationStatus status,
        T? data,
        string? errorMessage)
    {
        Status = status;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static OperationResult<T> Success(T data)
    {
        return new OperationResult<T>(
            OperationStatus.Success,
            data,
            null);
    }

    public static OperationResult<T> NotFound()
    {
        return new OperationResult<T>(
            OperationStatus.NotFound,
            default,
            null);
    }

    public static OperationResult<T> Forbidden()
    {
        return new OperationResult<T>(
            OperationStatus.Forbidden,
            default,
            null);
    }

    public static OperationResult<T> Conflict(string message)
    {
        return new OperationResult<T>(
            OperationStatus.Conflict,
            default,
            message);
    }

    public static OperationResult<T> InvalidInput(string message)
    {
        return new OperationResult<T>(
            OperationStatus.InvalidInput,
            default,
            message);
    }
}