
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;
using GemFlow.Services.GemstoneBatches.DTOs;

namespace GemFlow.Services.GemstoneBatches
{
    public class GemstoneBatchService
    {
        private readonly IGemstoneBatchRepository _repository;
        private readonly IGemstoneRepository _gemstoneRepository;

        public GemstoneBatchService(
            IGemstoneBatchRepository repository,
            IGemstoneRepository gemstoneRepository)
        {
            _repository = repository;
            _gemstoneRepository = gemstoneRepository;
        }

        // Get all batches
        public async Task<List<GemstoneBatchDto>> GetAllAsync()
        {
            var batches = await _repository.GetAllAsync();
            return batches.Select(MapToDto).ToList();
        }

        // Get batch by ID
        public async Task<GemstoneBatchDto?> GetByIdAsync(int id)
        {
            var batch = await _repository.GetByIdAsync(id);

            if (batch == null)
                return null;

            return MapToDto(batch);
        }

        // Add new batch
        public async Task<GemstoneBatchDto> AddAsync(GemstoneBatch batch)
        {
            if (string.IsNullOrWhiteSpace(batch.BatchCode))
                throw new ArgumentException("Batch code is required.");

            if (string.IsNullOrWhiteSpace(batch.Type))
                throw new ArgumentException("Batch type is required.");

            batch.BatchCode = batch.BatchCode.Trim();
            batch.Type = batch.Type.Trim();

            if (await _repository.CodeExistsAsync(batch.BatchCode))
                throw new ArgumentException("Batch code already exists.");

            batch.Source = string.IsNullOrWhiteSpace(batch.Source)
                ? null
                : batch.Source.Trim();

            batch.CreatedAt = DateTime.UtcNow;
            batch.Status = "Available";

            await _repository.AddAsync(batch);

            return MapToDto(batch);
        }

        // Add an existing gemstone to a batch
        public async Task<GemstoneBatchDto> AddGemstoneAsync(
            int batchId,
            int gemstoneId)
        {
            var batch = await _repository.GetByIdAsync(batchId);

            if (batch == null)
                throw new KeyNotFoundException("Batch not found.");

            var gemstone = await _gemstoneRepository.GetByIdAsync(gemstoneId);

            if (gemstone == null)
                throw new KeyNotFoundException("Gemstone not found.");

            if (gemstone.GemstoneBatchId.HasValue)
                throw new ArgumentException(
                    "Gemstone already belongs to a batch.");

            if (!string.Equals(
                gemstone.Type,
                batch.Type,
                StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException(
                    "Gemstone type does not match batch type.");

            gemstone.GemstoneBatchId = batchId;

            await _gemstoneRepository.UpdateAsync(gemstone);

            // Reload the batch to get its updated gemstones
            batch = await _repository.GetByIdAsync(batchId);

            return MapToDto(batch!);
        }

        // Remove a gemstone from a batch
        public async Task<GemstoneBatchDto> RemoveGemstoneAsync(
            int batchId,
            int gemstoneId)
        {
            var batch = await _repository.GetByIdAsync(batchId);

            if (batch == null)
                throw new KeyNotFoundException("Batch not found.");

            var gemstone = await _gemstoneRepository.GetByIdAsync(gemstoneId);

            if (gemstone == null)
                throw new KeyNotFoundException("Gemstone not found.");

            if (gemstone.GemstoneBatchId != batchId)
                throw new ArgumentException(
                    "Gemstone does not belong to this batch.");

            gemstone.GemstoneBatchId = null;

            await _gemstoneRepository.UpdateAsync(gemstone);

            batch = await _repository.GetByIdAsync(batchId);

            return MapToDto(batch!);
        }

        // Delete a batch while keeping its gemstones
        public async Task DeleteAsync(int batchId)
        {
            var batch = await _repository.GetByIdAsync(batchId);

            if (batch == null)
                throw new KeyNotFoundException("Batch not found.");

            // Detach all gemstones from the batch
            foreach (var gemstone in batch.Gemstones)
            {
                gemstone.GemstoneBatchId = null;
                gemstone.GemstoneBatch = null;
            }

            // Delete only the batch
            await _repository.DeleteAsync(batch);
        }

        // Convert Entity to DTO
        private static GemstoneBatchDto MapToDto(GemstoneBatch batch)
        {
            return new GemstoneBatchDto
            {
                Id = batch.Id,
                BatchCode = batch.BatchCode,
                Type = batch.Type,
                Source = batch.Source,
                CreatedAt = batch.CreatedAt,
                Status = batch.Status,

                GemstoneCount = batch.Gemstones.Count,

                TotalWeight = batch.Gemstones.Sum(g => g.CurrentWeight),

                Gemstones = batch.Gemstones.Select(g => new GemstoneInBatchDto
                {
                    Id = g.Id,
                    Code = g.Code,
                    Type = g.Type,
                    CurrentWeight = g.CurrentWeight,
                    Color = g.Color,
                    Clarity = g.Clarity,
                    Status = g.Status
                }).ToList()
            };
        }
    }
}
