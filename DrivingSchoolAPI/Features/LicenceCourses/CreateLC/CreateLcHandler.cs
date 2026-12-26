using DrivingSchoolAPI.Data;
using DrivingSchoolAPI.Domain.Comon.Results;
using DrivingSchoolAPI.Domain.LicenceCourses;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchoolAPI.Features.LicenceCourses.CreateLC;

public sealed class CreateLcHandler(DataContext db)
{
    public async Task<Result<Guid>> HandleAync(CreateLcRequest req)
    {
        var result = LicenceCourse.Create(req.CourseName, req.Category, req.StartDate, req.EndDate);

        if (result.IsFailure) return Result<Guid>.Failure(result.Error);
        
        var lc = result.Value!;
        if (await db.LicenceCourses.AnyAsync(c => c.CourseName == lc.CourseName))
            return Result<Guid>.Failure(LcErrors.CourseNameTaken);

        db.LicenceCourses.Add(lc);
        await db.SaveChangesAsync();

        return Result<Guid>.Success(lc.Id);

    }
}