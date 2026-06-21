namespace EmployeeManagement.Application.Shared;

public class ApiResult
{
    public bool IsSuccess { get; }
    public string Message { get; }
    public ResultStatus Status { get; }
    public IReadOnlyList<string> Errors { get; }

    protected ApiResult(bool isSuccess, string message, ResultStatus status, IReadOnlyList<string>? errors = null)
    {
        IsSuccess = isSuccess;
        Message = message;
        Status = status;
        Errors = errors ?? [];
    }

    public static ApiResult Success(string message = "Operation ` successfully.")
        => new(true, message, ResultStatus.Ok);

    public static ApiResult NoContent(string message = "")
        => new(true, message, ResultStatus.NoContent);

    public static ApiResult Failure(string message, ResultStatus status = ResultStatus.BadRequest,
        IReadOnlyList<string>? errors = null)
        => new(false, message, status, errors);

    public static ApiResult Failure(IReadOnlyList<string> errors,
        ResultStatus status = ResultStatus.BadRequest)
        => new(false, "One or more validation errors occurred.", status, errors);

    public static ApiResult NotFound(string message = "Resource not found.")
        => new(false, message, ResultStatus.NotFound);

    public static ApiResult Unauthorized(string message = "Unauthorized access.")
        => new(false, message, ResultStatus.Unauthorized);

    public static ApiResult Forbidden(string message = "Access denied.")
        => new(false, message, ResultStatus.Forbidden);

    public static ApiResult Conflict(string message = "A conflict occurred.")
        => new(false, message, ResultStatus.Conflict);

    public static ApiResult UnprocessableEntity(string message = "Unprocessable entity.",
        IReadOnlyList<string>? errors = null)
        => new(false, message, ResultStatus.UnprocessableEntity, errors);
}

public sealed class ApiResult<T> : ApiResult
{
    public T? Data { get; }

    private ApiResult(bool isSuccess, string message, ResultStatus status, T? data,
        IReadOnlyList<string>? errors = null)
        : base(isSuccess, message, status, errors)
    {
        Data = data;
    }

    public static ApiResult<T> Success(T data, string message = "Operation completed successfully.")
        => new(true, message, ResultStatus.Ok, data);

    public static ApiResult<T> Created(T data, string message = "Resource created successfully.")
        => new(true, message, ResultStatus.Created, data);

    public new static ApiResult<T> Failure(string message, ResultStatus status = ResultStatus.BadRequest,
        IReadOnlyList<string>? errors = null)
        => new(false, message, status, default, errors);

    public new static ApiResult<T> Failure(IReadOnlyList<string> errors,
        ResultStatus status = ResultStatus.BadRequest)
        => new(false, "One or more validation errors occurred.", status, default, errors);

    public new static ApiResult<T> NotFound(string message = "Resource not found.")
        => new(false, message, ResultStatus.NotFound, default);

    public new static ApiResult<T> Unauthorized(string message = "Unauthorized access.")
        => new(false, message, ResultStatus.Unauthorized, default);

    public new static ApiResult<T> Forbidden(string message = "Access denied.")
        => new(false, message, ResultStatus.Forbidden, default);

    public new static ApiResult<T> Conflict(string message = "A conflict occurred.")
        => new(false, message, ResultStatus.Conflict, default);

    public new static ApiResult<T> UnprocessableEntity(string message = "Unprocessable entity.",
        IReadOnlyList<string>? errors = null)
        => new(false, message, ResultStatus.UnprocessableEntity, default, errors);
}
