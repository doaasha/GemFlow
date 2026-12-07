
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;
using GemFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GemFlow.Infrastructure.Repositories
{
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly GemFlowDbContext _context;

        public InventoryTransactionRepository(GemFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryTransaction>> GetAllAsync()
        {
            return await _context.InventoryTransactions
                .Include(t => t.Gemstone)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<InventoryTransaction?> GetByIdAsync(int id)
        {
            return await _context.InventoryTransactions
                .Include(t => t.Gemstone)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<InventoryTransaction>> GetByGemstoneIdAsync(int gemstoneId)
        {
            return await _context.InventoryTransactions
                .Include(t => t.Gemstone)
                .Where(t => t.GemstoneId == gemstoneId)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .ToListAsync();
        }

        public async Task<InventoryTransaction?> GetLatestByGemstoneIdAsync(int gemstoneId)
        {
            return await _context.InventoryTransactions
                .Where(t => t.GemstoneId == gemstoneId)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(InventoryTransaction transaction)
        {
            await _context.InventoryTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
