using FluentValidation;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Quills.Domain.Validators;

public class CampaignValidator : AbstractDomainValidation<Campaign>
{
    public CampaignValidator()
    {
        RuleFor(campaign => campaign.Id)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignModeIsRequired);

        RuleFor(campaign => campaign.Profile.Title)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleIsRequired)
            .MinimumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignTitleMinimumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleMinimumLengthNotReached)
            .MaximumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignTitleMaximumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleMaximumLengthExceeded);
        
        RuleFor(campaign => campaign.Profile.Synopsis)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisIsRequired)
            .MinimumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignSynopsysMinimumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMinimumLengthNotReached)
            .MaximumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignSynopsysMaximumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMaximumLengthExceeded);
    }

    public CampaignValidator ValidateInvites()
    {
        RuleFor(campaign => campaign.Invites)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignInvitesNotAdded);
        
        return this;
    }
}