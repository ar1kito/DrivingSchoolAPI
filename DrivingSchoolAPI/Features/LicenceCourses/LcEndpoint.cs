using DrivingSchoolAPI.Features.LicenceCourses.CreateLC;
using DrivingSchoolAPI.Features.LicenceCourses.DeleteLc;
using DrivingSchoolAPI.Features.LicenceCourses.GetAllLc;
using DrivingSchoolAPI.Features.LicenceCourses.GetByIdLc;
using DrivingSchoolAPI.Features.LicenceCourses.UpdateLc;

namespace DrivingSchoolAPI.Features.LicenceCourses;

public static class LcEndpoint
{
    public static void AddLcHandlers(this IServiceCollection services)
    {
        services.AddScoped<CreateLcHandler>();
        services.AddScoped<GetAllLcHandler>();
        services.AddScoped<GetByIdHandlerLc>();
        services.AddScoped<DeleteLcHandler>();
        services.AddScoped<UpdateLcHandler>();
    }

    public static void MapLcEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/app/licence-courses").WithTags("LicenceCourses");
        
        CreateLcEndpoint.Map(group);
        GetAllLcEndpoint.Map(group);
        GetByIdLcEndpoint.Map(group);
        DeleteLcEndpoint.Map(group);
        UpdateLcEndpoint.Map(group);
    }
}