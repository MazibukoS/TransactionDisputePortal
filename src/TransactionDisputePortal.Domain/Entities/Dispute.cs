using TransactionDisputePortal.Domain.Enums;

namespace TransactionDisputePortal.Domain.Entities;

public class Dispute
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public Guid CustomerId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DisputeStatus Status { get; set; } = DisputeStatus.Pending;
    public DateTime SubmittedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolutionNotes { get; set; }

    // Navigation
    public Transaction? Transaction { get; set; }
}