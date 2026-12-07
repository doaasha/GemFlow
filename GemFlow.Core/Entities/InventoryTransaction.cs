
using GemFlow.Core.Enums;

namespace GemFlow.Core.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        public int GemstoneId { get; set; }

        public InventoryTransactionType TransactionType { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string? Notes { get; set; }

        public Gemstone? Gemstone { get; set; }
    }
}
