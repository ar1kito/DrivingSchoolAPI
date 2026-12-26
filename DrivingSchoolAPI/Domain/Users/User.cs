using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Domain.Users;

public enum UserRole { Manager, Instructor, Learner}

public sealed class User
{
    private User() {}
    
    private User(string username, Email email, UserRole role)
    {
        Username = username;
        Email = email;
        Role = role;
    }

    public Guid Id { get;private set; } =  Guid.NewGuid();
    public string Username { get;private set; }
    public Email Email { get;private set; }
    public UserRole Role { get;private set; }

    public static Result<User> Create(string username, Email email, UserRole role)
    {
        var usernameTrim = username.Trim();
        if (usernameTrim.Length < 1 || usernameTrim.Length > 99)
            return Result<User>.Failure(UserErrors.UserNameInvalid);
        if (!Enum.IsDefined(role))
            return Result<User>.Failure(UserErrors.UserRoleRequired);
        var user = new User(usernameTrim, email, role);
        
        return Result<User>.Success(user);
    }
    
}