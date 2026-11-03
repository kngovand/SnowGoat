using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;
using SnowGoat.web.Persistence;

namespace SnowGoat.web.Services
{
    public class ResortService
    {
        private readonly ApplicationDbContext _context;

        // Receiving via dependency injection, supplied from the application's service container
        public ResortService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Resort>> GetAllResortsAsync()
        {
            var resorts = await _context.Resorts
                .Select(r => r)
                .ToListAsync();
                
            return resorts;
        }

        public async Task<Resort?> GetResortByIdAsync(int id)
        {
            var resort = await _context.Resorts
                .Where(r => r.Id == id)
                .FirstOrDefaultAsync();

            return resort;
        }

        public async Task<Resort?> PutResortByIdAsync(int id, Resort resort)
        {

            var existingResort = await _context.Resorts
                .Where(r => r.Id == id)
                .FirstOrDefaultAsync();

            if (existingResort != null)
            {
                existingResort.Name = resort.Name;
                existingResort.Description = resort.Description;
                existingResort.Location = resort.Location;
                existingResort.ImageUrl = resort.ImageUrl;
                existingResort.WebsiteUrl = resort.WebsiteUrl;

                await _context.SaveChangesAsync();
            }

            return existingResort;
        }

        public async Task<Resort?> DeleteResortByIdAsync(int id)
        {
            var resort = await _context.Resorts
                .Where(r => r.Id == id)
                .FirstOrDefaultAsync();

            if (resort != null)
            {
                _context.Resorts.Remove(resort);
                await _context.SaveChangesAsync();
            }

            return resort;
        }

        public async Task<Resort?> PostResortAsync(Resort resort)
        {
            var results = await _context.Resorts.AddAsync(resort);
            await _context.SaveChangesAsync();
            return results.Entity;
        }
    }
}