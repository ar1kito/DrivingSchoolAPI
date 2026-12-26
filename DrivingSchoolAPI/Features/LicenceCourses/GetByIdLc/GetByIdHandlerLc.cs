using DrivingSchoolAPI.Data;
using DrivingSchoolAPI.Domain.Comon.Results;
using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses.GetByIdLc;

public class GetByIdHandlerLc
{
    private readonly DataContext _db;

    public GetByIdHandlerLc(DataContext db)
    {
        _db = db;
    }
    public async Task<Result<LcResponse>> GetById(Guid id)
    {
        var lc = await _db.LicenceCourses.FindAsync(id);
        if (lc == null) return Result<LcResponse>.Failure(LcErrors.NotFound);

        return Result<LcResponse>.Success(lc.ToResponce());
    }
}