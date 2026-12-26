using System.Net.Mail;
using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Domain.Users;

public sealed record Email
{
    public const int MaxLength = 254;
    
    public string Value { get;  }
    
    private Email(string value) => Value = value;

    public static Result<Email> Create(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result<Email>.Failure(UserErrors.EmailRequired);
        
        var normalized = email.Trim().ToLowerInvariant();
        
        if (normalized.Length > MaxLength)
            return Result<Email>.Failure(UserErrors.EmailTooLong);
        if (!MailAddress.TryCreate(normalized, out var parsed) || parsed.Address != normalized)
            return Result<Email>.Failure(UserErrors.EmailInvalid);
        
        return Result<Email>.Success(new Email(normalized));
    }
    
    public override string ToString() => Value;
}