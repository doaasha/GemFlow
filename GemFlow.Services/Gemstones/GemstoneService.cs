
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;

namespace GemFlow.Services.Gemstones
{
    public class GemstoneService : IGemstoneService
    {
        private readonly IGemstoneRepository _repository;

        public GemstoneService(IGemstoneRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Gemstone>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Gemstone?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid gemstone ID.");

            return await _repository.GetByIdAsync(id);
        }

        public async Task<Gemstone> CreateAsync(Gemstone gemstone)
        {
            ValidateGemstone(gemstone);

            if (await _repository.CodeExistsAsync(gemstone.Code.Trim()))
            {
                throw new InvalidOperationException(
                    "A gemstone with this code already exists.");
            }

            gemstone.Code = gemstone.Code.Trim();

            await _repository.AddAsync(gemstone);

            return gemstone;
        }

        public async Task<bool> UpdateAsync(int id, Gemstone gemstone)
        {
            ValidateGemstone(gemstone);

            var existingGemstone = await _repository.GetByIdAsync(id);

            if (existingGemstone is null)
                return false;

            var code = gemstone.Code.Trim();

            var gemstoneWithSameCode =
                await _repository.GetByCodeAsync(code);

            if (gemstoneWithSameCode is not null &&
                gemstoneWithSameCode.Id != id)
            {
                throw new InvalidOperationException(
                    "A gemstone with this code already exists.");
            }

            existingGemstone.Code = code;
            existingGemstone.Type = gemstone.Type.Trim();
            existingGemstone.RawWeight = gemstone.RawWeight;
            existingGemstone.CurrentWeight = gemstone.CurrentWeight;
            existingGemstone.Color = gemstone.Color.Trim();
            existingGemstone.Clarity = gemstone.Clarity.Trim();
            existingGemstone.Source = gemstone.Source?.Trim();
            existingGemstone.Status = gemstone.Status.Trim();

            await _repository.UpdateAsync(existingGemstone);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid gemstone ID.");

            var gemstone = await _repository.GetByIdAsync(id);

            if (gemstone is null)
                return false;

            await _repository.DeleteAsync(gemstone);

            return true;
        }

        private static void ValidateGemstone(Gemstone gemstone)
        {
            ArgumentNullException.ThrowIfNull(gemstone);

            if (string.IsNullOrWhiteSpace(gemstone.Code))
                throw new ArgumentException("Gemstone code is required.");

            if (string.IsNullOrWhiteSpace(gemstone.Type))
                throw new ArgumentException("Gemstone type is required.");

            if (string.IsNullOrWhiteSpace(gemstone.Color))
                throw new ArgumentException("Gemstone color is required.");

            if (string.IsNullOrWhiteSpace(gemstone.Clarity))
                throw new ArgumentException("Gemstone clarity is required.");

            if (string.IsNullOrWhiteSpace(gemstone.Status))
                throw new ArgumentException("Gemstone status is required.");

            if (gemstone.RawWeight < 0 || gemstone.CurrentWeight < 0)
                throw new ArgumentException("Weights cannot be negative.");

            if (gemstone.CurrentWeight > gemstone.RawWeight)
                throw new ArgumentException(
                    "Current weight cannot exceed raw weight.");
        }
    }
}
