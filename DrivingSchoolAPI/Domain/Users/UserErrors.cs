using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Domain.Users;


public static class UserErrors
{ 
    public static readonly Error EmailRequired = Error.Validation("Email is required."); 
    public static readonly Error EmailTooLong  = 
        Error.Validation($"Email must be {Email.MaxLength} characters or fewer."); 
    public static readonly Error EmailInvalid = Error.Validation("Email format is invalid."); 
    public static readonly Error EmailTaken = 
        Error.Conflict("A user with this email already exists."); 
    public static readonly Error UserNameInvalid = 
        Error.BadRequest("A user with this email already exists."); 
    public static readonly Error UserRoleRequired = 
        Error.BadRequest("A user with this email already exists."); 
    public static readonly Error NotFound = Error.NotFound("User was not found."); 
}