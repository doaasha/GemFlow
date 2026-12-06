using GemFlow.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GemFlow.Infrastructure.Data
{
    public class GemFlowDbContext : DbContext
    {
        public GemFlowDbContext(DbContextOptions<GemFlowDbContext> options)
            : base(options)
        {
        }

        public DbSet<Gemstone> Gemstones => Set<Gemstone>();

        public DbSet<GemstoneOperation> GemstoneOperations
            => Set<GemstoneOperation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Gemstone: أوزان الأحجار
            modelBuilder.Entity<Gemstone>()
                .Property(g => g.RawWeight)
                .HasPrecision(18, 4);

            modelBuilder.Entity<Gemstone>()
                .Property(g => g.CurrentWeight)
                .HasPrecision(18, 4);

            // GemstoneOperation: أوزان العمليات وتكاليفها
            modelBuilder.Entity<GemstoneOperation>()
                .Property(o => o.WeightBefore)
                .HasPrecision(18, 4);

            modelBuilder.Entity<GemstoneOperation>()
                .Property(o => o.WeightAfter)
                .HasPrecision(18, 4);

            modelBuilder.Entity<GemstoneOperation>()
                .Property(o => o.Cost)
                .HasPrecision(18, 2);
        }
    }
}