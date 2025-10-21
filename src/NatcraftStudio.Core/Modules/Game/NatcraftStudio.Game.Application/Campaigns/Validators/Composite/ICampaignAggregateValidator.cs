using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Validators.Composite;

public interface ICampaignAggregateValidator
{
    Task ValidateNewInvite(NewInviteRequest request);
    Task ValidateInviteStatus(InviteStatusRequest request);
    Task ValidateCampaignActivity(CampaignActivityRequest request);
    Task ValidateCampaignProgress(CampaignProgressModel request);
    Task ValidateCampaignId(CampaignId campaignId);
}