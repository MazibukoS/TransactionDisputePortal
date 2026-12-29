using Microsoft.EntityFrameworkCore;
using TransactionDisputePortal.Domain.Entities;

namespace TransactionDisputePortal.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Transactions.AnyAsync())
            return;

        var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var transactions = new List<Transaction>
        {
            new()
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Amount = 129.99m,
                Merchant = "Amazon",
                Reference = "AMZ-1001",
                TransactionDate = DateTime.UtcNow.AddDays(-5),
                Status = "Completed"
            },
            new()
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Amount = 45.50m,
                Merchant = "Uber",
                Reference = "UBR-2044",
                TransactionDate = DateTime.UtcNow.AddDays(-2),
                Status = "Completed"
            },
            new()
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Amount = 899.00m,
                Merchant = "Apple Store",
                Reference = "APL-7781",
                TransactionDate = DateTime.UtcNow.AddDays(-10),
                Status = "Completed"
            }
        };

        context.Transactions.AddRange(transactions);
        await context.SaveChangesAsync();
    }
}