using TransactionDisputePortal.Application.DTOs;
using TransactionDisputePortal.Application.Interfaces;
using TransactionDisputePortal.Domain.Entities;
using TransactionDisputePortal.Domain.Enums;

namespace TransactionDisputePortal.Application.Services;

public class DisputeService : IDisputeService
{
    private readonly IDisputeRepository _disputeRepository;
    private readonly ITransactionRepository _transactionRepository;

    public DisputeService(
        IDisputeRepository disputeRepository,
        ITransactionRepository transactionRepository)
    {
        _disputeRepository = disputeRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<DisputeDto> CreateDisputeAsync(Guid customerId, CreateDisputeRequest request)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.TransactionId)
            ?? throw new InvalidOperationException("Transaction not found");

        if (transaction.CustomerId != customerId)
            throw new UnauthorizedAccessException("You can only dispute your own transactions");

        var dispute = new Dispute
        {
            Id = Guid.NewGuid(),
            TransactionId = request.TransactionId,
            CustomerId = customerId,
            Reason = request.Reason,
            Description = request.Description,
            Status = DisputeStatus.Pending,
            SubmittedAt = DateTime.UtcNow
        };

        var created = await _disputeRepository.AddAsync(dispute);

        return new DisputeDto
        {
            Id = created.Id,
            TransactionId = created.TransactionId,
            Reason = created.Reason,
            Description = created.Description,
            Status = created.Status,
            SubmittedAt = created.SubmittedAt
        };
    }

    public async Task<IEnumerable<DisputeDto>> GetCustomerDisputesAsync(Guid customerId)
    {
        var disputes = await _disputeRepository.GetByCustomerIdAsync(customerId);

        return disputes.Select(d => new DisputeDto
        {
            Id = d.Id,
            TransactionId = d.TransactionId,
            Reason = d.Reason,
            Description = d.Description,
            Status = d.Status,
            SubmittedAt = d.SubmittedAt,
            ResolvedAt = d.ResolvedAt,
            ResolutionNotes = d.ResolutionNotes,
            Transaction = d.Transaction == null ? null : new TransactionDto
            {
                Id = d.Transaction.Id,
                Amount = d.Transaction.Amount,
                Merchant = d.Transaction.Merchant,
                Reference = d.Transaction.Reference,
                TransactionDate = d.Transaction.TransactionDate,
                Status = d.Transaction.Status
            }
        });
    }

    public async Task<DisputeDto?> GetDisputeByIdAsync(Guid id, Guid customerId)
    {
        var dispute = await _disputeRepository.GetByIdAsync(id);
        if (dispute == null || dispute.CustomerId != customerId)
            return null;

        return new DisputeDto
        {
            Id = dispute.Id,
            TransactionId = dispute.TransactionId,
            Reason = dispute.Reason,
            Description = dispute.Description,
            Status = dispute.Status,
            SubmittedAt = dispute.SubmittedAt,
            ResolvedAt = dispute.ResolvedAt,
            ResolutionNotes = dispute.ResolutionNotes,
            Transaction = dispute.Transaction == null ? null : new TransactionDto
            {
                Id = dispute.Transaction.Id,
                Amount = dispute.Transaction.Amount,
                Merchant = dispute.Transaction.Merchant,
                Reference = dispute.Transaction.Reference,
                TransactionDate = dispute.Transaction.TransactionDate,
                Status = dispute.Transaction.Status
            }
        };
    }
}