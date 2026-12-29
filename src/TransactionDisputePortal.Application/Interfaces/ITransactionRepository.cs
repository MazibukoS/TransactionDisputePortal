using TransactionDisputePortal.Domain.Entities;

namespace TransactionDisputePortal.Application.Interfaces;

public interface ITransactionRepository
{
    Task<IEnumerable<Transaction>> GetByCustomerIdAsync(Guid customerId);
    Task<Transaction?> GetByIdAsync(Guid id);
}