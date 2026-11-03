using SnowGoat.web.Models;
using SnowGoat.web.Services;

namespace SnowGoat.web.Endpoints
{
    public static class ResortEndpoint
    {
        public static void MapResortEndpoints(this WebApplication app)
        {
            var resortGroup = app.MapGroup("/api/resort");

            resortGroup.MapGet("", Get); 
            resortGroup.MapGet("/{id}", GetById); 
            resortGroup.MapPost("/", Post);
            resortGroup.MapPut("/{id}", PutById);
            resortGroup.MapDelete("/{id}", DeleteById);
        }

        private static async Task<IResult> Get(ResortService resortService)
        {
            var results = await resortService.GetAllResortsAsync();

            return Results.Ok(results);
        }

        private static async Task<IResult> GetById(ResortService resortService, int id)
        {
            var results = await resortService.GetResortByIdAsync(id);

            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> DeleteById(ResortService resortService, int id)
        {
            var results = await resortService.DeleteResortByIdAsync(id);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> PutById(ResortService resortService, Resort resort, int id)
        {
            var results = await resortService.PutResortByIdAsync(resort, id);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> Post(ResortService resortService, Resort resort)
        {
            var results = await resortService.PostResortAsync(resort);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

    }
}