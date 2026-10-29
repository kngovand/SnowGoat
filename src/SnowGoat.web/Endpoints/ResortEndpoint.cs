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
        }

        private static async Task<IResult> Get(ResortService resortService)
        {
            var resorts = await resortService.GetAllResortsAsync();

            return Results.Ok(resorts);
        }

        private static async Task<IResult> GetResortById(ResortService resortService, int id)
        {
            var resort = await resortService.GetResortByIdAsync(id);

            return resort is not null 
                ? Results.Ok(resort) 
                : Results.NotFound();
        }

    }
}