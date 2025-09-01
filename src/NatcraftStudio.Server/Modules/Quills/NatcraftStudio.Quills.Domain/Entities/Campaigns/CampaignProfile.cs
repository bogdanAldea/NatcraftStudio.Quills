using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Campaigns;

public record CampaignProfile
{
    public required string Title { get; init; } = null!;
    public required string? Synopsis { get; init; }
    public required IReadOnlyCollection<BaseTag> Tags { get; init; } = new List<BaseTag>();
}