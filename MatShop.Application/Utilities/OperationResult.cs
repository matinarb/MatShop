
namespace MatShop.Application.Utilities;

public class OperationResult
{
    public bool IsSuccess => Status == OperationResultStatus.Success;
    public string? Message { get; set; }
    public OperationResultStatus Status { get; set; }

    public static OperationResult Success(string? message = "Success")
        => new OperationResult
        {
            Status = OperationResultStatus.Success,
            Message = message
        };

    public static OperationResult NotFound(string? message = "Not Found")
        => new OperationResult
        {
            Status = OperationResultStatus.NotFound,
            Message = message
        };

    public static OperationResult Error(string? message = "Error")
        => new OperationResult
        {
            Status = OperationResultStatus.Error,
            Message = message
        };

    public static OperationResult BadRequest(string? message = "Bad Request")
        => new OperationResult
        {
            Status = OperationResultStatus.BadRequest,
            Message = message
        };

    public static OperationResult Unauthorized(string? message = "Unauthorized")
        => new OperationResult
        {
            Status = OperationResultStatus.Unauthorized,
            Message = message
        };

    public static OperationResult Forbidden(string? message = "Forbidden")
        => new OperationResult
        {
            Status = OperationResultStatus.Forbidden,
            Message = message
        };
}
public class OperationResult<T> : OperationResult
{
    public T? Data { get; set; }

    public static OperationResult<T> Success(T data, string? message = "Success")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.Success,
            Message = message,
            Data = data
        };

    public new static OperationResult<T> NotFound(string? message = "Not Found")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.NotFound,
            Message = message
        };

    public new static OperationResult<T> Error(string? message = "Error")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.Error,
            Message = message
        };

    public new static OperationResult<T> BadRequest(string? message = "Bad Request")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.BadRequest,
            Message = message
        };
    public new static OperationResult<T> Unauthorized(string? message = "Unauthorized")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.Unauthorized,
            Message = message
        };

    public new static OperationResult<T> Forbidden(
        string? message = "Forbidden")
        => new OperationResult<T>
        {
            Status = OperationResultStatus.Forbidden,
            Message = message
        };

}

public enum OperationResultStatus
{
    Success = 200,
    NotFound = 404,
    Error = 500,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403
}
