using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SnowGoat.web.Services;

namespace SnowGoat.web.Endpoints
{
    public static class ResortEndpoint
    {
        public static void MapResortEndpoints(this WebApplication app)
        {
            app.MapGet("/testresort", (ResortService resortService) =>
            {
                var testResort = resortService.GetTestResort();
                return Results.Ok(testResort);
            });
        }
    }
}