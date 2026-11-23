using System.ComponentModel.DataAnnotations;
using SnowGoat.web.Models;
using SnowGoat.web.Services;

namespace SnowGoat.web.Endpoints
{
    public static class WeatherConditionsEndpoint
    {
        public static void MapWeatherConditionsEndpoints(this WebApplication app)
        {
            var weatherConditionsGroup = app.MapGroup("/api/resort/{resortId}/weatherconditions");

            weatherConditionsGroup.MapGet("", Get);
            weatherConditionsGroup.MapGet("/latest", GetLatest);
            weatherConditionsGroup.MapGet("/{id}", GetById);
            weatherConditionsGroup.MapPost("", Post).RequireAuthorization();
        }

        private static async Task<IResult> Get(
            WeatherConditionsService weatherConditionsService,
            int resortId)
        {
            if (resortId <= 0)
                return Results.BadRequest("Resort id must be a positive integer.");

            var results = await weatherConditionsService.GetAllWeatherConditionsAsync(resortId);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound("Resort not found.");
        }

        private static async Task<IResult> GetLatest(
            WeatherConditionsService weatherConditionsService,
            int resortId)
        {
            if (resortId <= 0)
                return Results.BadRequest("Resort id must be a positive integer.");

            var results = await weatherConditionsService.GetLatestWeatherConditionsAsync(resortId);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }

        private static async Task<IResult> GetById(
            WeatherConditionsService weatherConditionsService,
            int resortId,
            int id)
        {
            if (resortId <= 0 || id <= 0)
                return Results.BadRequest("Resort ID and Weather Conditions ID must be positive.");

            var results = await weatherConditionsService.GetWeatherConditionsByIdAsync(resortId, id);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }


//Object validation needed
        private static async Task<IResult> Post(
            WeatherConditionsService weatherConditionsService,
            int resortId,
            WeatherConditions weatherConditions)
        {
            weatherConditions.ResortId = resortId;
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                weatherConditions,
                new ValidationContext(weatherConditions),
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

            var results = await weatherConditionsService.PostWeatherConditionsAsync(resortId, weatherConditions);

            if (results is null)
                return Results.NotFound("Resort not found.");

            return Results.Created(
                $"/api/resort/{resortId}/weatherconditions/{results.Id}",
                results);
        }
    }
}
