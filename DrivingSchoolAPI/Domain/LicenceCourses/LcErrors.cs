using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Domain.LicenceCourses;

public sealed class LcErrors
{
    public static readonly Error CourseNameRequired =
        Error.Validation("Course name is required.");

    public static readonly Error CourseNameTooLong =
        Error.Validation("Course name must be 100 characters or fewer.");

    public static readonly Error InvalidDuration =
        Error.Validation("Start date must be before end date.");

    public static readonly Error CourseNameTaken =
        Error.Conflict("A licence course with this name already exists.");

    public static readonly Error NotFound =
        Error.NotFound("Licence course was not found.");
}