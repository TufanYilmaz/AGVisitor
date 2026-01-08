namespace AGVisitor.Application.Common;

/// <summary>
/// Standard API response wrapper.
/// </summary>
public class ApiResult<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();
    
    public static ApiResult<T> SuccessResult(T data, string? message = null)
    {
        return new ApiResult<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message
        };
    }
    
    public static ApiResult<T> FailureResult(string error)
    {
        return new ApiResult<T>
        {
            IsSuccess = false,
            Errors = new List<string> { error }
        };
    }
    
    public static ApiResult<T> FailureResult(List<string> errors)
    {
        return new ApiResult<T>
        {
            IsSuccess = false,
            Errors = errors
        };
    }
}

/// <summary>
/// Non-generic version for responses without data.
/// </summary>
public class ApiResult : ApiResult<object>
{
    public static ApiResult Success(string? message = null)
    {
        return new ApiResult
        {
            IsSuccess = true,
            Message = message
        };
    }
    
    public new static ApiResult FailureResult(string error)
    {
        return new ApiResult
        {
            IsSuccess = false,
            Errors = new List<string> { error }
        };
    }
}
