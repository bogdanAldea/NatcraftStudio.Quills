using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Validators;

public class CampaignAggregateValidator
{
    public CampaignAggregateValidator(
        BaseValidator<CampaignId> campaignIdValidator, 
        BaseValidator<InviteId> inviteIdValidator, 
        BaseValidator<InviteStatusChangeRequest> inviteStatusChangeRequestValidator,
        BaseValidator<InviteSendRequest> inviteSendRequestValidator,
        BaseValidator<CampaignActivityChangeRequest> campaignActivityChangeRequestValidator)
    {
        CampaignIdValidator = campaignIdValidator;
        InviteIdValidator = inviteIdValidator;
        InviteStatusChangeRequestValidator = inviteStatusChangeRequestValidator;
        InviteSendRequestValidator = inviteSendRequestValidator;
        CampaignActivityChangeRequestValidator = campaignActivityChangeRequestValidator;
    }

    public BaseValidator<CampaignId> CampaignIdValidator { get; init; }
    public BaseValidator<InviteId> InviteIdValidator{ get; init; }
    public BaseValidator<InviteStatusChangeRequest> InviteStatusChangeRequestValidator{ get; init; }
    
    public BaseValidator<InviteSendRequest> InviteSendRequestValidator{ get; init; }
    public BaseValidator<CampaignActivityChangeRequest> CampaignActivityChangeRequestValidator{ get; init; }
}