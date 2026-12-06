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
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Gemstone> CreateAsync(Gemstone gemstone)
        {
            ArgumentNullException.ThrowIfNull(gemstone);

            if (string.IsNullOrWhiteSpace(gemstone.Code))
            {
                throw new ArgumentException(
                    "Gemstone code is required.",
                    nameof(gemstone));
            }

            var existingGemstone =
                await _repository.GetByCodeAsync(gemstone.Code);

            if (existingGemstone is not null)
            {
                throw new InvalidOperationException(
                    "A gemstone with this code already exists.");
            }

            await _repository.AddAsync(gemstone);

            return gemstone;
        }

        public async Task<bool> UpdateAsync(int id, Gemstone gemstone)
        {
            ArgumentNullException.ThrowIfNull(gemstone);

            var existingGemstone = await _repository.GetByIdAsync(id);

            if (existingGemstone is null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(gemstone.Code))
            {
                throw new ArgumentException(
                    "Gemstone code is required.",
                    nameof(gemstone));
            }

            var gemstoneWithSameCode =
                await _repository.GetByCodeAsync(gemstone.Code);

            if (gemstoneWithSameCode is not null &&
                gemstoneWithSameCode.Id != id)
            {
                throw new InvalidOperationException(
                    "A gemstone with this code already exists.");
            }

            existingGemstone.Code = gemstone.Code;
            existingGemstone.Type = gemstone.Type;
            existingGemstone.RawWeight = gemstone.RawWeight;
            existingGemstone.CurrentWeight = gemstone.CurrentWeight;
            existingGemstone.Color = gemstone.Color;
            existingGemstone.Clarity = gemstone.Clarity;
            existingGemstone.Source = gemstone.Source;
            existingGemstone.Status = gemstone.Status;

            await _repository.UpdateAsync(existingGemstone);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var gemstone = await _repository.GetByIdAsync(id);

            if (gemstone is null)
            {
                return false;
            }

            await _repository.DeleteAsync(gemstone);

            return true;
        }
    }
}