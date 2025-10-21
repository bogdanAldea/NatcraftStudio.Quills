using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Validators;

public class CampaignAggregateValidator : ICampaignAggregateValidator
{
    public CampaignAggregateValidator(
        BaseValidator<CampaignId> campaignIdValidator, 
        BaseValidator<InviteId> inviteIdValidator, 
        BaseValidator<InviteStatusRequest> inviteStatusValidator,
        BaseValidator<NewInviteRequest> newInviteValidator,
        BaseValidator<CampaignActivityRequest> campaignActivityValidator)
    {
        CampaignIdValidator = campaignIdValidator;
        InviteIdValidator = inviteIdValidator;
        InviteStatusValidator = inviteStatusValidator;
        NewInviteValidator = newInviteValidator;
        CampaignActivityValidator = campaignActivityValidator;
    }

    public BaseValidator<CampaignId> CampaignIdValidator { get; init; }
    public BaseValidator<InviteId> InviteIdValidator{ get; init; }
    public BaseValidator<InviteStatusRequest> InviteStatusValidator{ get; init; }
    
    public BaseValidator<NewInviteRequest> NewInviteValidator{ get; init; }
    public BaseValidator<CampaignActivityRequest> CampaignActivityValidator{ get; init; }
}