namespace NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

public record BaseRequest
{
    public required string RequestorId { get; init; }
    public required string RequestorEmail { get; init; }
}