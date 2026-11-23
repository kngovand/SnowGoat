using System.ComponentModel.DataAnnotations;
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
            liftDetailsGroup.MapPost("", Post).RequireAuthorization();
        }

        private static async Task<IResult> Get(LiftDetailsService liftDetailsService, int resortId)
        {
            if (resortId <= 0)
                return Results.BadRequest("Resort id must be a positive integer.");

            var results = await liftDetailsService.GetAllLiftDetailsAsync(resortId);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound("Resort not found.");
        }

        private static async Task<IResult> GetLatest(LiftDetailsService liftDetailsService, int resortId)
        {
            if (resortId <= 0)
                return Results.BadRequest("Resort id must be a positive integer.");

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
            if (resortId <= 0 || id <= 0)
                return Results.BadRequest("Resort ID and Lift ID must be positive.");

            var results = await liftDetailsService.GetLiftDetailsByIdAsync(resortId, id);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }


        //Object validation needed
        private static async Task<IResult> Post(
            LiftDetailsService liftDetailsService,
            int resortId,
            LiftDetails liftDetails)
        {
            liftDetails.ResortId = resortId;
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                liftDetails,
                new ValidationContext(liftDetails),
                errors,
                validateAllProperties: true
            );

            if (!isValid)
            {
                return Results.ValidationProblem(
                    errors
                        .SelectMany(e => e.MemberNames.Select(name =>
                            new { name, e.ErrorMessage }))
                        .GroupBy(e => e.name)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage ?? "Invalid value").ToArray()
                        )
                );
            }

            var results = await liftDetailsService.PostLiftDetailsAsync(resortId, liftDetails);

            if (results is null)
                return Results.NotFound("Resort not found.");

            return Results.Created($"/api/resort/{resortId}/liftdetails/{results.Id}", results);
        }
    }
}
