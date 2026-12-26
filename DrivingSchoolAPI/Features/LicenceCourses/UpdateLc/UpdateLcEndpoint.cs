using DrivingSchoolAPI.Features.Common;

namespace DrivingSchoolAPI.Features.LicenceCourses.UpdateLc;

public static class UpdateLcEndpoint
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapPut("/{id:guid}", async (UpdateLcRequest req, Guid id, UpdateLcHandler handler) =>
        {
            var result = await handler.HandleAsync(req, id);

            return result.NoContent();
        });
    }
}