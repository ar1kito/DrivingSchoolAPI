using DrivingSchoolAPI.Features.Common;

namespace DrivingSchoolAPI.Features.LicenceCourses.GetByIdLc;

public static class GetByIdLcEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:guid}", async (GetByIdHandlerLc handler, Guid id) =>
        {
            var result = await handler.GetById(id);
            return result.Ok();
        });
    }
}