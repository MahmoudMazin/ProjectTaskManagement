namespace ProjectTaskManagement.Application.Common.Models;

public class Result
{
    protected Result(bool isSuccess, IEnumerable<string> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors.ToArray();
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public string[] Errors { get; }

    public static Result Success() => new(true, Array.Empty<string>());

    public static Result Failure(params string[] errors) => new(false, errors);

    public static Result Failure(IEnumerable<string> errors) => new(false, errors);
}

public class Result<T> : Result
{
    private Result(T value) : base(true, Array.Empty<string>())
    {
        Value = value;
    }

    private Result(IEnumerable<string> errors) : base(false, errors)
    {
    }

    public T? Value { get; }

    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(params string[] errors) => new(errors);

    public static new Result<T> Failure(IEnumerable<string> errors) => new(errors);
}
