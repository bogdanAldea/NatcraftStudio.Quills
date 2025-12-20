using NatcraftStudio.Game.Contracts.Campaigns.Dtos;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Validators.Composite;

public interface ICampaignAggregateValidator
{
    Task ValidateNewInvite(NewInviteRequest request);
    Task ValidateInviteStatus(InviteStatusRequest request);
    Task ValidateCampaignActivity(CampaignActivityRequest request);
    Task ValidateCampaignId(CampaignId campaignId);
    Task ValidateCampaignRequest(CampaignRequest request);
}