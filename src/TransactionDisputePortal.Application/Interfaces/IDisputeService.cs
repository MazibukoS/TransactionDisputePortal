using TransactionDisputePortal.Application.DTOs;

namespace TransactionDisputePortal.Application.Interfaces;

public interface IDisputeService
{
    Task<DisputeDto> CreateDisputeAsync(Guid customerId, CreateDisputeRequest request);
    Task<IEnumerable<DisputeDto>> GetCustomerDisputesAsync(Guid customerId);
    Task<DisputeDto?> GetDisputeByIdAsync(Guid id, Guid customerId);
}