using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;
using SnowGoat.web.Persistence;
using SnowGoat.web.Services;

namespace SnowGoat.Tests;

public class SnowGoatTests
{
    [Fact]
    public void Resort_rejects_invalid_name()
    {
        var resort = new Resort
        {
            Name = "A",
            Location = "Colorado",
            Description = "A valid description"
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            resort,
            new ValidationContext(resort),
            results,
            validateAllProperties: true);

        Assert.False(isValid);
    }

    [Fact]
    public async Task Lift_details_for_missing_resort_returns_null()
    {
        await using var context = await CreateContextAsync();
        var service = new LiftDetailsService(context);

        var result = await service.PostLiftDetailsAsync(404, new LiftDetails());

        Assert.Null(result);
    }

    [Fact]
    public async Task Weather_list_for_missing_resort_returns_null()
    {
        await using var context = await CreateContextAsync();
        var service = new WeatherConditionsService(context);

        var result = await service.GetAllWeatherConditionsAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task Resort_post_persists_and_assigns_id()
    {
        await using var context = await CreateContextAsync();
        var service = new ResortService(context);

        var result = await service.PostResortAsync(new Resort
        {
            Name = "Test Resort",
            Location = "Test Location",
            Description = "Test Description"
        });

        Assert.True(result.Id > 0);
        Assert.Equal(1, await context.Resorts.CountAsync());
    }

    private static async Task<ApplicationDbContext> CreateContextAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        var context = new ApplicationDbContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();
        return context;
    }
}
