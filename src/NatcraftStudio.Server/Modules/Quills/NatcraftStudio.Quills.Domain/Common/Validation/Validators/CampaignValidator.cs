using FluentValidation;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Invites;
using NatcraftStudio.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Quills.Domain.Common.Validation.Validators;

public class CampaignValidator : AbstractDomainValidation<Campaign>
{
    public CampaignValidator()
    {
        RuleFor(campaign => campaign.Id)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignModeIsRequired);

        RuleFor(campaign => campaign.Profile.Title)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignTitleIsRequired)
            .MinimumLength(RuleConstants.ValidationRulesConstants.CampaignTitleMinimumLength)
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignTitleMinimumLengthNotReached)
            .MaximumLength(RuleConstants.ValidationRulesConstants.CampaignTitleMaximumLength)
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignTitleMaximumLengthExceeded);
        
        RuleFor(campaign => campaign.Profile.Synopsis)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignSynopsisIsRequired)
            .MinimumLength(RuleConstants.ValidationRulesConstants.CampaignSynopsysMinimumLength)
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMinimumLengthNotReached)
            .MaximumLength(RuleConstants.ValidationRulesConstants.CampaignSynopsysMaximumLength)
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMaximumLengthExceeded);
    }

    public CampaignValidator ValidateInvites()
    {
        RuleFor(campaign => campaign.Invites)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.RuleFailureMessages.CampaignInvitesNotAdded);
        
        return this;
    }
}