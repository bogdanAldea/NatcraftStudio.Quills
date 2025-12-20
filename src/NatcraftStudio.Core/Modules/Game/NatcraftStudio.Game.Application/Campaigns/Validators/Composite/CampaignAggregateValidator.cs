using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Contracts.Campaigns.Dtos;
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
    private readonly BaseValidator<CampaignRequest> _campaignRequestValidator;

    public CampaignAggregateValidator(
        BaseValidator<CampaignId> campaignIdValidator, 
        BaseValidator<InviteId> inviteIdValidator, 
        BaseValidator<InviteStatusRequest> inviteStatusValidator, 
        BaseValidator<NewInviteRequest> newInviteValidator, 
        BaseValidator<CampaignActivityRequest> campaignActivityValidator, 
        BaseValidator<CampaignRequest> campaignRequestValidator)
    {
        _campaignIdValidator = campaignIdValidator;
        _inviteIdValidator = inviteIdValidator;
        _inviteStatusValidator = inviteStatusValidator;
        _newInviteValidator = newInviteValidator;
        _campaignActivityValidator = campaignActivityValidator;
        _campaignRequestValidator = campaignRequestValidator;
    }

    public async Task ValidateNewInvite(NewInviteRequest request)
        => await _newInviteValidator.ValidateModelAsync(request);

    public async Task ValidateCampaignActivity(CampaignActivityRequest request)
        => await _campaignActivityValidator.ValidateModelAsync(request);

    public async Task ValidateCampaignId(CampaignId campaignId)
        => await _campaignIdValidator.ValidateModelAsync(campaignId);

    public async Task ValidateCampaignRequest(CampaignRequest request)
        => await _campaignRequestValidator.ValidateModelAsync(request);

    public async Task ValidateInviteStatus(InviteStatusRequest request)
        => await _inviteStatusValidator.ValidateModelAsync(request);
}