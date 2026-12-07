
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;
using GemFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GemFlow.Infrastructure.Repositories
{
    public class GemstoneBatchRepository : IGemstoneBatchRepository
    {
        private readonly GemFlowDbContext _context;

        public GemstoneBatchRepository(GemFlowDbContext context)
        {
            _context = context;
        }

        // Get all batches
        public async Task<List<GemstoneBatch>> GetAllAsync()
        {
            return await _context.GemstoneBatches
                .Include(b => b.Gemstones)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        // Get batch by ID
        public async Task<GemstoneBatch?> GetByIdAsync(int id)
        {
            return await _context.GemstoneBatches
                .Include(b => b.Gemstones)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        // Get batch by code
        public async Task<GemstoneBatch?> GetByCodeAsync(string batchCode)
        {
            return await _context.GemstoneBatches
                .Include(b => b.Gemstones)
                .FirstOrDefaultAsync(b => b.BatchCode == batchCode);
        }

        // Add new batch
        public async Task AddAsync(GemstoneBatch batch)
        {
            await _context.GemstoneBatches.AddAsync(batch);
            await _context.SaveChangesAsync();
        }

        // Check if batch code already exists
        public async Task<bool> CodeExistsAsync(string batchCode)
        {
            return await _context.GemstoneBatches
                .AnyAsync(b => b.BatchCode == batchCode);
        }

        // Delete batch
        public async Task DeleteAsync(GemstoneBatch batch)
        {
            _context.GemstoneBatches.Remove(batch);
            await _context.SaveChangesAsync();
        }
    }
}
