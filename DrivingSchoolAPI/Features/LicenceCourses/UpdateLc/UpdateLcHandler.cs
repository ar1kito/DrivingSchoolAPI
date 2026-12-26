using DrivingSchoolAPI.Data;
using DrivingSchoolAPI.Domain.Comon.Results;
using DrivingSchoolAPI.Domain.LicenceCourses;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchoolAPI.Features.LicenceCourses.UpdateLc;

public sealed class UpdateLcHandler
{
    private readonly DataContext _db;

    public UpdateLcHandler(DataContext dataContext)
    {
        _db = dataContext;
    }

    public async Task<Result> HandleAsync(UpdateLcRequest request, Guid id)
    {
        var licenceCourse =  await _db.LicenceCourses.FindAsync(id);
        if (licenceCourse == null)
            return Result.Failure(LcErrors.NotFound);
        var name = request.CourseName.Trim();
        if (await _db.LicenceCourses.AnyAsync(lc => lc.CourseName == name && lc.Id != id))
            return Result.Failure(LcErrors.CourseNameTaken);
        
        var result = licenceCourse.Update(
            request.CourseName, request.Category, 
            request.StartDate, request.EndDate);
        
        if (result.IsFailure) return result;
        
        await _db.SaveChangesAsync();
        return Result.Success();
    }
}