using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using SnowGoat.web.Models;
using SnowGoat.web.Persistence;

namespace SnowGoat.web.Services
{
    public class LiftDetailsService
    {
        private readonly ApplicationDbContext _context;
        // Receiving via dependency injection, supplied from the application's service container
        public LiftDetailsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<LiftDetails>> GetAllLiftDetailsAsync(int resortId)
        {
            var resort = await _context.Resorts.FindAsync(resortId);

            if (resort is null)
                return new List<LiftDetails>();

            var liftDetails = await _context.LiftDetails
                .Where(ld => ld.ResortId == resortId)
                .OrderByDescending(ld => ld.ObservedAt)
                .ThenByDescending(ld => ld.Id)
                .ToListAsync();
                
            return liftDetails;
        }

        public async Task<LiftDetails?> GetLatestLiftDetailsAsync(int resortId)
        {
            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return null;
            
            var liftDetails = await _context.LiftDetails
                .Where(ld => ld.ResortId == resortId && ld.ObservedAt != null)
                .OrderByDescending(ld => ld.ObservedAt)
                .ThenByDescending(ld => ld.Id)
                .FirstOrDefaultAsync();

            return liftDetails;
        }

        public async Task<LiftDetails?> GetLiftDetailsByIdAsync(int resortId, int id)
        {
            var resort = await _context.Resorts.FindAsync(resortId);
            
            if (resort is null)
                return null;

            var liftDetails = await _context.LiftDetails
                .FirstOrDefaultAsync(ld => ld.ResortId == resortId && ld.Id == id);

            return liftDetails;
        }

        public async Task<LiftDetails?> PostLiftDetailsAsync(int resortId, LiftDetails liftDetails)
        {
            var resort = await _context.Resorts.FindAsync(resortId);

            if (resort is null)
                return null;

            liftDetails.ResortId = resortId;

            var liftDetailsAdded = await _context.LiftDetails.AddAsync(liftDetails);
            await _context.SaveChangesAsync();

            return liftDetailsAdded.Entity;
        }
    }
}