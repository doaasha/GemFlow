
namespace GemFlow.Services.Inventory.DTOs
{
    public class InventoryTransactionDto
    {
        public int Id { get; set; }

        public int GemstoneId { get; set; }

        public string GemstoneCode { get; set; } = string.Empty;

        public string GemstoneType { get; set; } = string.Empty;

        public int TransactionType { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? Notes { get; set; }
    }
}
