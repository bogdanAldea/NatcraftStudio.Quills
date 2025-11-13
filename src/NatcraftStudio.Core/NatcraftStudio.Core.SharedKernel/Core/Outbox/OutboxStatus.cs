namespace NatcraftStudio.Core.SharedKernel.Core.Outbox;

public enum OutboxStatus
{
    Pending = 0,
    InProgress = 1,
    Processed = 2,
    Failed = 3
}