using Microsoft.EntityFrameworkCore;
using TransactionDisputePortal.Application.Interfaces;
using TransactionDisputePortal.Domain.Entities;
using TransactionDisputePortal.Infrastructure.Data;

namespace TransactionDisputePortal.Infrastructure.Repositories;

public class DisputeRepository : IDisputeRepository
{
    private readonly AppDbContext _context;

    public DisputeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Dispute> AddAsync(Dispute dispute)
    {
        _context.Disputes.Add(dispute);
        await _context.SaveChangesAsync();
        return dispute;
    }

    public async Task<IEnumerable<Dispute>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Disputes
            .Include(d => d.Transaction)
            .Where(d => d.CustomerId == customerId)
            .OrderByDescending(d => d.SubmittedAt)
            .ToListAsync();
    }

    public async Task<Dispute?> GetByIdAsync(Guid id)
    {
        return await _context.Disputes
            .Include(d => d.Transaction)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}