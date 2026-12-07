
namespace GemFlow.Core.Entities
{
    public class GemstoneBatch
    {
        public int Id { get; set; }

        public string BatchCode { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Source { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Available";

      
        public ICollection<Gemstone> Gemstones { get; set; }
            = new List<Gemstone>();
    }
}
