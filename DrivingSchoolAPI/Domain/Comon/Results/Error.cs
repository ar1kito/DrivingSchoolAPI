namespace DrivingSchoolAPI.Domain.Comon.Results;

public sealed record Error(string Message,  ErrorType Type)
{
    public static readonly Error None = new("",  ErrorType.Failure);
    public static Error Validation(string msg) => new(msg, ErrorType.Validation);
    public static Error NotFound(string msg) => new(msg, ErrorType.NotFound);
    public static Error BadRequest(string msg) => new(msg, ErrorType.BadRequest);
    public static Error Conflict(string msg) => new(msg, ErrorType.Conflict);
    public static Error Unauthorized(string msg) => new(msg, ErrorType.Unauthorized);
}