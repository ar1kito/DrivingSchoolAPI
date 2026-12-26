using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Features.Common;

public static  class ResultExstention
{
    public static IResult Ok<T>(this Result<T> result)
    {
        return result.IsSuccess ? Results.Ok(result.Value) : result.Error.Problem();
    }

    public static IResult Created<T>(this Result<T> result, Func<T, string> uri)
    {
        return result.IsSuccess ? 
            Results.Created(uri(result.Value!), result.Value) : result.Error.Problem();
    }

    public static IResult NoContent(this Result result)
    {
        return result.IsSuccess ?  Results.NoContent() : result.Error.Problem();
    }
    private static IResult Problem(this Error error)
    {
        var body = new{message = error.Message};
        return error.Type switch
        {
            ErrorType.Validation => Results.BadRequest(body),
            ErrorType.NotFound => Results.NotFound(body),
            ErrorType.Conflict => Results.Conflict(body),
            ErrorType.Unauthorized => Results.Unauthorized(),
            _ => Results.Json(body, statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}