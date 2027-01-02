namespace Application.Common.Models;

/// <summary>
/// Represents the result of an operation with success/failure status and optional data
/// </summary>
/// <typeparam name="T">The type of data returned on success</typeparam>
public class OperationResult<T>
{
    public bool IsSuccess { get; private init; }
    public T? Data { get; private init; }

    /// <summary>Why the operation failed. Empty when it succeeded</summary>
    public AppError? Error { get; private init; }

    public static OperationResult<T> Success(T data) => new() { IsSuccess = true, Data = data };

    public static OperationResult<T> Failure(AppError error) => new() { Error = error };
}

/// <summary>
/// Operation result without data (for void operations like Delete)
/// </summary>
public class OperationResult
{
    public bool IsSuccess { get; private init; }

    /// <summary>Why the operation failed. Empty when it succeeded</summary>
    public AppError? Error { get; private init; }

    public static OperationResult Success() => new() { IsSuccess = true };

    public static OperationResult Failure(AppError error) => new() { Error = error };
}
