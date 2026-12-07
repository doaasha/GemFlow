
using GemFlow.Core.Entities;

namespace GemFlow.Core.Interfaces
{
    public interface IGemstoneBatchRepository
    {
        Task<List<GemstoneBatch>> GetAllAsync();

        Task<GemstoneBatch?> GetByIdAsync(int id);

        Task<GemstoneBatch?> GetByCodeAsync(string batchCode);

        Task AddAsync(GemstoneBatch batch);

        Task<bool> CodeExistsAsync(string batchCode);

        Task DeleteAsync(GemstoneBatch batch);
    }
}
