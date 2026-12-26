using DrivingSchoolAPI.Domain.Comon.Results;

namespace DrivingSchoolAPI.Domain.LicenceCourses;

public sealed class LicenceCourse
{
    private LicenceCourse(){}
    private LicenceCourse(string courseName, Category category, DateOnly startDate, DateOnly endDate)
    {
        CourseName = courseName;
        Category = category;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = false;
    }

    public Guid Id { get;private set; } =  Guid.NewGuid();
    public string CourseName { get; private set; } = string.Empty;
    public Category  Category { get;private set; }
    public DateOnly StartDate { get;private set; }
    public DateOnly EndDate { get;private set; }
    public bool IsActive { get;private set; }

    public static Result<LicenceCourse> Create(string courseName, 
        Category category, 
        DateOnly startDate,
        DateOnly endDate)
    {
        courseName = courseName.Trim();
        var result = Validate(courseName, startDate, endDate);
        if(result.IsFailure) return Result<LicenceCourse>.Failure(result.Error)!;

        var lc = new LicenceCourse(courseName, category, startDate, endDate);
        return Result<LicenceCourse>.Success(lc); 
    }

    public Result Update(string courseName, Category category, DateOnly startDate, DateOnly endDate)
    {
        courseName = courseName.Trim();
        var result = Validate(courseName, startDate, endDate);
        if (result.IsFailure) return Result.Failure(result.Error);

        CourseName = courseName;
        Category = category;
        StartDate = startDate;
        EndDate = endDate;
        return  Result.Success();
    }

    private static Result Validate(string courseName, DateOnly startDate, DateOnly endDate)
    {
        if (string.IsNullOrWhiteSpace(courseName))
            return Result.Failure(LcErrors.CourseNameRequired);
        if (courseName.Length > 100)
            return Result.Failure(LcErrors.CourseNameTooLong);
        if (startDate >= endDate)
            return Result.Failure(LcErrors.InvalidDuration);
        return Result.Success();
    }

}