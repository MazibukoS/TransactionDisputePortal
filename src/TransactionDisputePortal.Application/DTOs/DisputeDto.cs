using TransactionDisputePortal.Domain.Enums;

namespace TransactionDisputePortal.Application.DTOs;

public class DisputeDto
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DisputeStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolutionNotes { get; set; }

    public TransactionDto? Transaction { get; set; }
}