using DrivingSchoolAPI.Features.Common;

namespace DrivingSchoolAPI.Features.LicenceCourses.GetAllLc;

public static class GetAllLcEndpoint
{
   public static void Map(IEndpointRouteBuilder app)
   {
      app.MapGet("/", async (GetAllLcHandler lcHandler) =>
      {
         var result = await lcHandler.GetAll();
         return result.Ok();
      });
   }
}