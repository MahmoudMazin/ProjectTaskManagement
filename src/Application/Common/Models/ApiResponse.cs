namespace ProjectTaskManagement.Application.Common.Models;

public class ApiResponse
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public string[] Errors { get; init; } = Array.Empty<string>();

    public static ApiResponse Ok(string? message = null) => new()
    {
        Success = true,
        Message = message
    };

    public static ApiResponse Fail(IEnumerable<string> errors, string? message = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors.ToArray()
    };

    public static ApiResponse FromResult(Result result, string? successMessage = null)
    {
        return result.IsSuccess
            ? Ok(successMessage)
            : Fail(result.Errors);
    }
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static new ApiResponse<T> Fail(IEnumerable<string> errors, string? message = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors.ToArray()
    };

    public static ApiResponse<T> FromResult(Result<T> result, string? successMessage = null)
    {
        return result.IsSuccess
            ? Ok(result.Value!, successMessage)
            : Fail(result.Errors);
    }
}
