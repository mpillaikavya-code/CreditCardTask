using Microsoft.EntityFrameworkCore;
using CreditCardApi.Domain.Entities;

namespace CreditCardApi.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Card> Cards { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Card-Transaction relationship
            modelBuilder.Entity<Card>()
                .HasMany(c => c.Transactions)       // Navigation property
                .WithOne(t => t.Card)               // Each transaction has one Card
                .HasForeignKey(t => t.CardId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting card with transactions

            // Configure decimal precision for Amounts and CreditLimit
            modelBuilder.Entity<Card>()
                .Property(c => c.CreditLimit)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            // Optional: Configure indexes for performance
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.CardId);

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.TransactionDate);
        }
    }
}