using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;
using SnowGoat.web.Persistence;

namespace SnowGoat.web.Services
{
    public class WeatherConditionsService
    {
        private readonly ApplicationDbContext _context;

        // Receiving via dependency injection, supplied from the application's service container
        public WeatherConditionsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WeatherConditions>> GetAllWeatherConditionsAsync(int resortId)
        {
            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return new List<WeatherConditions>();

            var weatherConditions = await _context.WeatherConditions
                .Where(weather => weather.ResortId == resortId)
                .OrderByDescending(weather => weather.ObservedAt)
                .ThenByDescending(weather => weather.Id)
                .ToListAsync();

            return weatherConditions;
        }

        public async Task<WeatherConditions?> GetLatestWeatherConditionsAsync(int resortId)
        {

            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return null;

            var weatherCondition = await _context.WeatherConditions
                .Where(weather => weather.ResortId == resortId && weather.ObservedAt != null)
                .OrderByDescending(weather => weather.ObservedAt)
                .ThenByDescending(weather => weather.Id)
                .FirstOrDefaultAsync();

            return weatherCondition;
        }

        public async Task<WeatherConditions?> GetWeatherConditionsByIdAsync(int resortId, int id)
        {
            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return null;

            var weatherCondition = await _context.WeatherConditions
                .FirstOrDefaultAsync(weather => weather.ResortId == resortId && weather.Id == id);

            return weatherCondition;
        }

        public async Task<WeatherConditions?> PostWeatherConditionsAsync(
            int resortId,
            WeatherConditions weatherCondition)
        {
            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return null;

            weatherCondition.ResortId = resortId;

            var results = await _context.WeatherConditions.AddAsync(weatherCondition);
            await _context.SaveChangesAsync();
            return results.Entity;
        }
    }
}