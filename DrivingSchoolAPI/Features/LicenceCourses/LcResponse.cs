using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses;

public record LcResponse(
    Guid Id,
    string CourseName,
    Category Category,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsActive);