
using GemFlow.Core.Entities;

namespace GemFlow.Core.Interfaces
{
    public interface IGemstoneRepository
    {
        Task<List<Gemstone>> GetAllAsync();
        Task<Gemstone?> GetByIdAsync(int id);
        Task<Gemstone?> GetByCodeAsync(string code);
        Task AddAsync(Gemstone gemstone);
        Task UpdateAsync(Gemstone gemstone);
        Task DeleteAsync(Gemstone gemstone);
        Task<bool> ExistsAsync(int id);
        Task<bool> CodeExistsAsync(string code);
    }
}
