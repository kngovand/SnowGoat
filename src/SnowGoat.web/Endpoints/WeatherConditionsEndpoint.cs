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
            weatherConditionsGroup.MapPost("", Post);
        }

        private static async Task<IResult> Get(
            WeatherConditionsService weatherConditionsService,
            int resortId)
        {
            var results = await weatherConditionsService.GetAllWeatherConditionsAsync(resortId);

            return Results.Ok(results);
        }

        private static async Task<IResult> GetLatest(
            WeatherConditionsService weatherConditionsService,
            int resortId)
        {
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
            var results = await weatherConditionsService.GetWeatherConditionsByIdAsync(resortId, id);

            return results is not null
                ? Results.Ok(results)
                : Results.NotFound();
        }

        private static async Task<IResult> Post(
            WeatherConditionsService weatherConditionsService,
            int resortId,
            WeatherConditions weatherConditions)
        {
            var results = await weatherConditionsService.PostWeatherConditionsAsync(resortId, weatherConditions);

            if (results is null)
            {
                return Results.NotFound();
            }

            return Results.Created(
                $"/api/resort/{resortId}/weatherconditions/{results.Id}",
                results);
        }
    }
}
