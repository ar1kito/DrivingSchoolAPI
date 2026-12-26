using DrivingSchoolAPI.Data;
using DrivingSchoolAPI.Domain.Comon.Results;
using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses.DeleteLc;

public class DeleteLcHandler
{
    private readonly DataContext _db;
    public DeleteLcHandler(DataContext db)
    {
        _db = db;
    }

    public async Task<Result> DeleteLc(Guid id)
    {
        var lc = await _db.LicenceCourses.FindAsync(id);
        if (lc == null) return Result.Failure(LcErrors.NotFound);
        
        _db.LicenceCourses.Remove(lc);
        
        await _db.SaveChangesAsync();
        return Result.Success();
    }
}