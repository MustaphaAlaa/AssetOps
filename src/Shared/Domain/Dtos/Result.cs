using System.Net;

namespace Shared.Domain.Dtos;


public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }
    public HttpStatusCode StatusCode { get; } // Optional: Use a custom enum instead to keep it pure

    protected Result(bool success, T value, string error, HttpStatusCode code)
    {
        IsSuccess = success;
        Value = value;
        Error = error;
        StatusCode = code;
    }

    public static Result<T> Success(T value, HttpStatusCode code = HttpStatusCode.OK)
        => new(true, value, null, code);

    public static Result<T> Failure(string error, HttpStatusCode code = HttpStatusCode.BadRequest)
        => new(false, default, error, code);
}