using NatcraftStudio.Campaign.Domain.Identifiers;

namespace NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;

public record InviteBuildModel
{
    public required CampaignId CampaignId { get; set; }
    
    public required string InvitedPersonEmail { get; set; }
}