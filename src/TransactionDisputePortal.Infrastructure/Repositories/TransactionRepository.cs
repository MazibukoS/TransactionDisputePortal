using Microsoft.EntityFrameworkCore;
using TransactionDisputePortal.Application.Interfaces;
using TransactionDisputePortal.Domain.Entities;
using TransactionDisputePortal.Infrastructure.Data;

namespace TransactionDisputePortal.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Transaction>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Transactions
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(Guid id)
    {
        return await _context.Transactions.FindAsync(id);
    }
}