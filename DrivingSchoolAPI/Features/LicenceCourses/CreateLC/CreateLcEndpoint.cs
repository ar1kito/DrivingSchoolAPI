using DrivingSchoolAPI.Features.Common;

namespace DrivingSchoolAPI.Features.LicenceCourses.CreateLC;

public static class CreateLcEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (CreateLcRequest request, CreateLcHandler handler) =>
            {
                var result = await handler.HandleAync(request);

                return result.Created(id => $"/api/licence-courses/{id}");
            }
            );
    }
}