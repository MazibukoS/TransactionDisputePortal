namespace TransactionDisputePortal.Application.DTOs;

public class CreateDisputeRequest
{
    public Guid TransactionId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}