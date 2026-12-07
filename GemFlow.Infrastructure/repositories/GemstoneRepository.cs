
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;
using GemFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GemFlow.Infrastructure.Repositories
{
    public class GemstoneRepository : IGemstoneRepository
    {
        private readonly GemFlowDbContext _context;

        public GemstoneRepository(GemFlowDbContext context)
        {
            _context = context;
        }

        // Get all gemstones
        public async Task<List<Gemstone>> GetAllAsync()
        {
            return await _context.Gemstones
                .AsNoTracking()
                .ToListAsync();
        }

        // Get gemstone by ID
        public async Task<Gemstone?> GetByIdAsync(int id)
        {
            return await _context.Gemstones
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        // Get gemstone by code
        public async Task<Gemstone?> GetByCodeAsync(string code)
        {
            return await _context.Gemstones
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Code == code);
        }

        // Add new gemstone
        public async Task AddAsync(Gemstone gemstone)
        {
            await _context.Gemstones.AddAsync(gemstone);
            await _context.SaveChangesAsync();
        }

        // Update gemstone
        public async Task UpdateAsync(Gemstone gemstone)
        {
            var trackedGemstone = _context.Gemstones.Local
                .FirstOrDefault(g => g.Id == gemstone.Id);

            if (trackedGemstone != null)
            {
                _context.Entry(trackedGemstone)
                    .CurrentValues.SetValues(gemstone);
            }
            else
            {
                _context.Gemstones.Update(gemstone);
            }

            await _context.SaveChangesAsync();
        }

        // Delete gemstone
        public async Task DeleteAsync(Gemstone gemstone)
        {
            _context.Gemstones.Remove(gemstone);
            await _context.SaveChangesAsync();
        }

        // Check if gemstone exists
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Gemstones
                .AnyAsync(g => g.Id == id);
        }

        // Check if gemstone code exists
        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _context.Gemstones
                .AnyAsync(g => g.Code == code);
        }
    }
}
