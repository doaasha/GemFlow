
using GemFlow.Core.Entities;

namespace GemFlow.Core.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        Task<List<InventoryTransaction>> GetAllAsync();

        Task<InventoryTransaction?> GetByIdAsync(int id);

        Task<List<InventoryTransaction>> GetByGemstoneIdAsync(int gemstoneId);

        Task<InventoryTransaction?> GetLatestByGemstoneIdAsync(int gemstoneId);

        Task AddAsync(InventoryTransaction transaction);
    }
}
