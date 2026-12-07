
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

        public DbSet<InventoryTransaction> InventoryTransactions
            => Set<InventoryTransaction>();

        public DbSet<GemstoneBatch> GemstoneBatches
            => Set<GemstoneBatch>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Gemstone>(entity =>
            {
                entity.HasIndex(g => g.Code)
                    .IsUnique();

                entity.Property(g => g.RawWeight)
                    .HasPrecision(18, 4);

                entity.Property(g => g.CurrentWeight)
                    .HasPrecision(18, 4);

                entity.HasMany(g => g.Operations)
                    .WithOne(o => o.Gemstone)
                    .HasForeignKey(o => o.GemstoneId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<GemstoneOperation>(entity =>
            {
                entity.Property(o => o.WeightBefore)
                    .HasPrecision(18, 4);

                entity.Property(o => o.WeightAfter)
                    .HasPrecision(18, 4);

                entity.Property(o => o.Cost)
                    .HasPrecision(18, 2);
            });

            modelBuilder.Entity<InventoryTransaction>(entity =>
            {
                entity.HasOne(t => t.Gemstone)
                    .WithMany(g => g.InventoryTransactions)
                    .HasForeignKey(t => t.GemstoneId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Gemstone Batch configuration
            modelBuilder.Entity<GemstoneBatch>(entity =>
            {
                entity.HasIndex(b => b.BatchCode)
                    .IsUnique();

                entity.Property(b => b.BatchCode)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(b => b.Type)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(b => b.Source)
                    .HasMaxLength(200);

                entity.Property(b => b.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasMany(b => b.Gemstones)
                    .WithOne(g => g.GemstoneBatch)
                    .HasForeignKey(g => g.GemstoneBatchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
