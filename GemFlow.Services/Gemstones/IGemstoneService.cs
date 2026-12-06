using GemFlow.Core.Entities;

namespace GemFlow.Services.Gemstones
{
    public interface IGemstoneService
    {
        Task<List<Gemstone>> GetAllAsync();

        Task<Gemstone?> GetByIdAsync(int id);

        Task<Gemstone> CreateAsync(Gemstone gemstone);

        Task<bool> UpdateAsync(int id, Gemstone gemstone);

        Task<bool> DeleteAsync(int id);
    }
}