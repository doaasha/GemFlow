
namespace GemFlow.Core.Entities
{
    public class Gemstone
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public decimal RawWeight { get; set; }

        public decimal CurrentWeight { get; set; }

        public string Color { get; set; } = string.Empty;

        public string Clarity { get; set; } = string.Empty;

        public string? Source { get; set; }

        public string Status { get; set; } = string.Empty;

        
        public int? GemstoneBatchId { get; set; }

        public GemstoneBatch? GemstoneBatch { get; set; }

        public ICollection<GemstoneOperation> Operations { get; set; }
            = new List<GemstoneOperation>();

        public ICollection<InventoryTransaction> InventoryTransactions { get; set; }
            = new List<InventoryTransaction>();
    }
}
