
using GemFlow.Core.Entities;
using GemFlow.Core.Interfaces;
using GemFlow.Core.Enums;
using GemFlow.Services.Inventory.DTOs;

namespace GemFlow.Services.Inventory
{
    public class InventoryTransactionService
    {
        private readonly IInventoryTransactionRepository _repository;
        private readonly IGemstoneRepository _gemstoneRepository;

        public InventoryTransactionService(
            IInventoryTransactionRepository repository,
            IGemstoneRepository gemstoneRepository)
        {
            _repository = repository;
            _gemstoneRepository = gemstoneRepository;
        }

        // Get all inventory transactions
        public async Task<List<InventoryTransactionDto>> GetAllAsync()
        {
            var transactions = await _repository.GetAllAsync();

            return transactions.Select(MapToDto).ToList();
        }

        // Get current stock status of a gemstone
        public async Task<string> GetCurrentStockStatusAsync(int gemstoneId)
        {
            var gemstone = await _gemstoneRepository.GetByIdAsync(gemstoneId);

            if (gemstone == null)
                throw new KeyNotFoundException("Gemstone not found.");

            var latestTransaction =
                await _repository.GetLatestByGemstoneIdAsync(gemstoneId);

            if (latestTransaction == null)
                return "Out of Stock";

            return latestTransaction.TransactionType == InventoryTransactionType.StockIn
                ? "In Stock"
                : "Out of Stock";
        }

        // Get transaction by ID
        public async Task<InventoryTransactionDto?> GetByIdAsync(int id)
        {
            var transaction = await _repository.GetByIdAsync(id);

            if (transaction == null)
                return null;

            return MapToDto(transaction);
        }

        // Get transactions by gemstone ID
        public async Task<List<InventoryTransactionDto>> GetByGemstoneIdAsync(
            int gemstoneId)
        {
            var gemstone = await _gemstoneRepository.GetByIdAsync(gemstoneId);

            if (gemstone == null)
                throw new KeyNotFoundException("Gemstone not found.");

            var transactions =
                await _repository.GetByGemstoneIdAsync(gemstoneId);

            return transactions.Select(MapToDto).ToList();
        }

        // Add new inventory transaction
        public async Task<InventoryTransactionDto> AddAsync(
            InventoryTransaction transaction)
        {
            if (transaction.GemstoneId <= 0)
                throw new ArgumentException("Invalid gemstone ID.");

            if (!Enum.IsDefined(
                typeof(InventoryTransactionType),
                transaction.TransactionType))
            {
                throw new ArgumentException("Invalid transaction type.");
            }

            var gemstone = await _gemstoneRepository.GetByIdAsync(
                transaction.GemstoneId);

            if (gemstone == null)
                throw new KeyNotFoundException("Gemstone not found.");

            // Get previous transactions for this gemstone
            var previousTransactions =
                await _repository.GetByGemstoneIdAsync(
                    transaction.GemstoneId);

            var lastTransaction = previousTransactions
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .FirstOrDefault();

            // Prevent duplicate stock entry
            if (transaction.TransactionType == InventoryTransactionType.StockIn &&
                lastTransaction?.TransactionType == InventoryTransactionType.StockIn)
            {
                throw new ArgumentException(
                    "Gemstone is already in stock.");
            }

            // Prevent stock out when gemstone is not in stock
            if (transaction.TransactionType == InventoryTransactionType.StockOut &&
                (lastTransaction == null ||
                 lastTransaction.TransactionType == InventoryTransactionType.StockOut))
            {
                throw new ArgumentException(
                    "Gemstone is not currently in stock.");
            }

            if (transaction.TransactionDate == default)
                transaction.TransactionDate = DateTime.UtcNow;

            await _repository.AddAsync(transaction);

            transaction.Gemstone = gemstone;

            return MapToDto(transaction);
        }

        // Convert Entity to DTO
        private static InventoryTransactionDto MapToDto(
            InventoryTransaction transaction)
        {
            return new InventoryTransactionDto
            {
                Id = transaction.Id,
                GemstoneId = transaction.GemstoneId,
                GemstoneCode = transaction.Gemstone?.Code ?? string.Empty,
                GemstoneType = transaction.Gemstone?.Type ?? string.Empty,
                TransactionType = (int)transaction.TransactionType,
                TransactionDate = transaction.TransactionDate,
                Notes = transaction.Notes
            };
        }
    }
}
