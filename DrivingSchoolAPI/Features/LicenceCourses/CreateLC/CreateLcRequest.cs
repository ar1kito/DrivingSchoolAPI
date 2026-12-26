using DrivingSchoolAPI.Domain.LicenceCourses;

namespace DrivingSchoolAPI.Features.LicenceCourses.CreateLC;

public record CreateLcRequest(string CourseName, 
    Category Category, DateOnly StartDate, DateOnly EndDate);