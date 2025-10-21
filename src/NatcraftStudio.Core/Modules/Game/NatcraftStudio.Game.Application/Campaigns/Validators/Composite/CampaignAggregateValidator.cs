using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Validators.Composite;

public class CampaignAggregateValidator : ICampaignAggregateValidator
{
    private readonly BaseValidator<CampaignId> _campaignIdValidator;
    private readonly BaseValidator<InviteId> _inviteIdValidator;
    private readonly BaseValidator<InviteStatusRequest> _inviteStatusValidator;
    private readonly BaseValidator<NewInviteRequest> _newInviteValidator;
    private readonly BaseValidator<CampaignActivityRequest> _campaignActivityValidator;
    private readonly BaseValidator<CampaignProgressModel> _campaignProgressValidator;

    public CampaignAggregateValidator(
        BaseValidator<CampaignId> campaignIdValidator, 
        BaseValidator<InviteId> inviteIdValidator, 
        BaseValidator<InviteStatusRequest> inviteStatusValidator, 
        BaseValidator<NewInviteRequest> newInviteValidator, 
        BaseValidator<CampaignActivityRequest> campaignActivityValidator, 
        BaseValidator<CampaignProgressModel> campaignProgressValidator)
    {
        _campaignIdValidator = campaignIdValidator;
        _inviteIdValidator = inviteIdValidator;
        _inviteStatusValidator = inviteStatusValidator;
        _newInviteValidator = newInviteValidator;
        _campaignActivityValidator = campaignActivityValidator;
        _campaignProgressValidator = campaignProgressValidator;
    }

    public async Task ValidateNewInvite(NewInviteRequest request)
        => await _newInviteValidator.ValidateModelAsync(request);

    public async Task ValidateCampaignActivity(CampaignActivityRequest request)
        => await _campaignActivityValidator.ValidateModelAsync(request);

    public async Task ValidateCampaignProgress(CampaignProgressModel request)
        => await _campaignProgressValidator.ValidateModelAsync(request);

    public async Task ValidateCampaignId(CampaignId campaignId)
        => await _campaignIdValidator.ValidateModelAsync(campaignId);

    public async Task ValidateInviteStatus(InviteStatusRequest request)
        => await _inviteStatusValidator.ValidateModelAsync(request);
}