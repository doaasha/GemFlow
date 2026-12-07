
namespace GemFlow.Core.Entities
{
    public class GemstoneOperation
    {
        public int Id { get; set; }

        public int GemstoneId { get; set; }

        public string OperationType { get; set; } = string.Empty;

        public decimal WeightBefore { get; set; }

        public decimal WeightAfter { get; set; }

        public decimal Cost { get; set; }

        public DateTime OperationDate { get; set; } = DateTime.UtcNow;

        public string? Notes { get; set; }

        public Gemstone? Gemstone { get; set; }
    }
}
