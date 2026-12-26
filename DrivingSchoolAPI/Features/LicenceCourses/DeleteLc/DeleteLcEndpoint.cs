using DrivingSchoolAPI.Features.Common;

namespace DrivingSchoolAPI.Features.LicenceCourses.DeleteLc;

public static class DeleteLcEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:guid}", async (Guid id, DeleteLcHandler handler) =>
        {
            var result = await handler.DeleteLc(id);
            return result.NoContent();
        });
    }
}