namespace NatcraftStudio.Core.SharedKernel.Core.Outbox;

public class OutboxMessage
{
    public Guid Id { get; init; }
    
    public OutboxStatus Status { get; set; } = OutboxStatus.Pending;
    
    public DateTime OccuredOnDate { get; init; }
    
    public DateTime? ProcessedOnDate { get; set; }
    
    public string MessageType { get; set; } = null!;
    
    public string Payload { get; init; } = null!;

    public string? Error { get; set; }
}