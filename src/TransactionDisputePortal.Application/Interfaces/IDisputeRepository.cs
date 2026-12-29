using TransactionDisputePortal.Domain.Entities;

namespace TransactionDisputePortal.Application.Interfaces;

public interface IDisputeRepository
{
    Task<Dispute> AddAsync(Dispute dispute);
    Task<IEnumerable<Dispute>> GetByCustomerIdAsync(Guid customerId);
    Task<Dispute?> GetByIdAsync(Guid id);
}