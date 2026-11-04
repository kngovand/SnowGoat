using SnowGoat.web.Models;
using SnowGoat.web.Services;

namespace SnowGoat.web.Endpoints
{
    public static class LiftDetailsEndpoint
    {
        public static void MapLiftDetailsEndpoints(this WebApplication app)
        {
            var liftDetailsGroup = app.MapGroup("/api/resort/{resortId}/liftdetails");

            liftDetailsGroup.MapGet("", Get);
            liftDetailsGroup.MapGet("/latest", GetLatest);
            liftDetailsGroup.MapGet("/{id}", GetById);
            liftDetailsGroup.MapPost("", Post);
        }

        private static async Task<IResult> Get(LiftDetailsService liftDetailsService, int resortId)
        {
            var results = await liftDetailsService.GetAllLiftDetailsAsync(resortId);

            return Results.Ok(results);
        }

        private static async Task<IResult> GetLatest(LiftDetailsService liftDetailsService, int resortId)
        {
            var results = await liftDetailsService.GetLatestLiftDetailsAsync(resortId);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }

        private static async Task<IResult> GetById(
            LiftDetailsService liftDetailsService,
            int resortId,
            int id)
        {
            var results = await liftDetailsService.GetLiftDetailsByIdAsync(resortId, id);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }

        private static async Task<IResult> Post(
            LiftDetailsService liftDetailsService,
            int resortId,
            LiftDetails liftDetails)
        {
            var results = await liftDetailsService.PostLiftDetailsAsync(resortId, liftDetails);

            if (results is null)
            {
                return Results.NotFound();
            }

            return Results.Created($"/api/resort/{resortId}/liftdetails/{results.Id}", results);
        }
    }
}
