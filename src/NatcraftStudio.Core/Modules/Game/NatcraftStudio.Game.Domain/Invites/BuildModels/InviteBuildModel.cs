using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Invites.BuildModels;

public record InviteBuildModel
{
    public required CampaignId CampaignId { get; set; }
    
    public required string InvitedPersonEmail { get; set; }
}