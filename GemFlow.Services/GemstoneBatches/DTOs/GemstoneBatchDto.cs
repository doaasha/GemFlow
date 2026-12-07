
namespace GemFlow.Services.GemstoneBatches.DTOs
{
    public class GemstoneBatchDto
    {
        public int Id { get; set; }

        public string BatchCode { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Source { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; } = string.Empty;

        // Calculated properties
        public int GemstoneCount { get; set; }

        public decimal TotalWeight { get; set; }

        // Stones inside the batch
        public List<GemstoneInBatchDto> Gemstones { get; set; }
            = new List<GemstoneInBatchDto>();
    }

    public class GemstoneInBatchDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public decimal CurrentWeight { get; set; }

        public string Color { get; set; } = string.Empty;

        public string Clarity { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
