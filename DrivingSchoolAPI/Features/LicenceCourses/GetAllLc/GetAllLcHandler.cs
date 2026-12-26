using DrivingSchoolAPI.Data;
using DrivingSchoolAPI.Domain.Comon.Results;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchoolAPI.Features.LicenceCourses.GetAllLc;

public class GetAllLcHandler
{
    private readonly DataContext _db;
    public GetAllLcHandler(DataContext db)
    {
        _db = db;
    }

    public async Task<Result<List<LcResponse>>> GetAll()
    {
        var lcs = await _db.LicenceCourses.Select(lc => lc.ToResponce()).ToListAsync();
        return Result<List<LcResponse>>.Success(lcs);
    }
}