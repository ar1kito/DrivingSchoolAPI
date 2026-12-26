using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses;

public static class LcMapper
{
    public static LcResponse ToResponce(this LicenceCourse lc)
    {
        var lcR = new LcResponse(
            lc.Id,
            lc.CourseName,
            lc.Category,
           lc.StartDate,
            lc.EndDate,
            lc.IsActive
        );
        return lcR;
    }
}