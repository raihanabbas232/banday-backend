namespace Banday.Application.Common.Models;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public int? ErrorCode { get; private set; }

    private Result() { }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };

    public static Result<T> Failure(string error, int? code = null) =>
        new() { IsSuccess = false, Error = error, ErrorCode = code };
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public int? ErrorCode { get; private set; }

    private Result() { }

    public static Result Success() => new() { IsSuccess = true };

    public static Result Failure(string error, int? code = null) =>
        new() { IsSuccess = false, Error = error, ErrorCode = code };
}