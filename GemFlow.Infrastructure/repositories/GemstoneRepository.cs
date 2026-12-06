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

        public async Task<List<Gemstone>> GetAllAsync()
        {
            return await _context.Gemstones
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Gemstone?> GetByIdAsync(int id)
        {
            return await _context.Gemstones
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Gemstone?> GetByCodeAsync(string code)
        {
            return await _context.Gemstones
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Code == code);
        }

        public async Task AddAsync(Gemstone gemstone)
        {
            await _context.Gemstones.AddAsync(gemstone);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Gemstone gemstone)
        {
            _context.Gemstones.Update(gemstone);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Gemstone gemstone)
        {
            _context.Gemstones.Remove(gemstone);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Gemstones
                .AnyAsync(g => g.Id == id);
        }
    }
}