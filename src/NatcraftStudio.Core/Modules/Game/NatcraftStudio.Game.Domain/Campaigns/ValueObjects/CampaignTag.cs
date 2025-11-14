using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Campaigns.ValueObjects;

public record CampaignTag
{
    public CampaignId OwnerId { get; set; }
    public required string Value { get; init; }
}