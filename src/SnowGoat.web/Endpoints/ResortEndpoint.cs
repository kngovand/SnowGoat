using System.ComponentModel.DataAnnotations;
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
            resortGroup.MapPost("", Post).RequireAuthorization();
            resortGroup.MapPut("/{id}", PutById).RequireAuthorization();
            resortGroup.MapDelete("/{id}", DeleteById).RequireAuthorization();
        }

        private static async Task<IResult> Get(ResortService resortService)
        {
            var results = await resortService.GetAllResortsAsync();
            
            return Results.Ok(results);
        }

        private static async Task<IResult> GetById(ResortService resortService, int id)
        {
            if (id <= 0)
                return Results.BadRequest("Resort ID must be a positive integer.");

            var results = await resortService.GetResortByIdAsync(id);

            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> DeleteById(ResortService resortService, int id)
        {
            if (id <= 0)
                return Results.BadRequest("Resort ID must be a positive integer.");

            var results = await resortService.DeleteResortByIdAsync(id);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> PutById(ResortService resortService, Resort resort, int id)
        {
            if (id <= 0)
                return Results.BadRequest("Resort ID must be a positive integer.");

            var errors = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(
                resort,
                new ValidationContext(resort),
                errors,
                validateAllProperties: true);

            if (!isValid)
            {
                return Results.ValidationProblem(
                    errors
                        .SelectMany(error => error.MemberNames.Select(name =>
                            new { name, error.ErrorMessage }))
                        .GroupBy(error => error.name)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.ErrorMessage ?? "Invalid value").ToArray()));
            }

            var results = await resortService.PutResortByIdAsync(resort, id);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }


        //Object validation needed
        private static async Task<IResult> Post(ResortService resortService, Resort resort)
        {
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                resort,
                new ValidationContext(resort),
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

            var results = await resortService.PostResortAsync(resort);

            return Results.Created($"/api/resort/{results.Id}", results);
        }

    }
}