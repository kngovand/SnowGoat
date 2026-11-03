using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using SnowGoat.web.Models;
using SnowGoat.web.Services;
using SnowGoat.web.Persistence;

namespace SnowGoat.web.Endpoints
{
    public static class ResortEndpoint
    {
        public static void MapResortEndpoints(this WebApplication app)
        {
            var resortGroup = app.MapGroup("/api/resort");

            resortGroup.MapGet("", Get);
            resortGroup.MapGet("/{id}", GetResortById);
            resortGroup.MapPost("/", Post);
            resortGroup.MapPut("/{id}", PutResortById);
            resortGroup.MapDelete("/{id}", DeleteResortById);
        }

        private static async Task<IResult> Get(ResortService resortService)
        {
            var results = await resortService.GetAllResortsAsync();

            return Results.Ok(results);
        }

        private static async Task<IResult> GetResortById(ResortService resortService, int id)
        {
            var results = await resortService.GetResortByIdAsync(id);

            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> DeleteResortById(ResortService resortService, int id)
        {
            var results = await resortService.DeleteResortByIdAsync(id);
            
            return results is not null 
                ? Results.Ok(results) 
                : Results.NotFound();
        }

        private static async Task<IResult> PutResortById(ResortService resortService, int id, Resort resort)
        {
            var results = await resortService.PutResortByIdAsync(id, resort);
            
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