using Microsoft.EntityFrameworkCore;
using TransactionDisputePortal.Domain.Entities;

namespace TransactionDisputePortal.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Dispute> Disputes => Set<Dispute>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dispute>()
            .HasOne(d => d.Transaction)
            .WithMany()
            .HasForeignKey(d => d.TransactionId);
    }
}