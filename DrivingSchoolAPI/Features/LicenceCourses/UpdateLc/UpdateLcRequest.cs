using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses.UpdateLc;

public record UpdateLcRequest
{
    public string CourseName { get; set; }
    public Category  Category { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }
}