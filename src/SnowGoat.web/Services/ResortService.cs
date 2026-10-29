using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;
using SnowGoat.web.Persistence;

namespace SnowGoat.web.Services
{
    public class ResortService
    {
        private readonly ApplicationDbContext _context;

        // Receiving via dependency injection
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
    }
}