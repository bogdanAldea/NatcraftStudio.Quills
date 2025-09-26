using FluentValidation;
using NatcraftStudio.SharedKernel.Core.DomainValidation;
using Campaign = NatcraftStudio.Quills.Domain.Aggregates.Campaigns.Campaign;

namespace NatcraftStudio.Quills.Domain.Validators;

public class CampaignValidator : AbstractDomainValidation<Campaign>
{
    public CampaignValidator()
    {
        RuleFor(campaign => campaign.Id)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignModeIsRequired);

        RuleFor(campaign => campaign.Title)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleIsRequired)
            
            .MinimumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignTitleMinimumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleMinimumLengthNotReached)
            
            .MaximumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignTitleMaximumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignTitleMaximumLengthExceeded);
        
        RuleFor(campaign => campaign.Synopsis)
            .NotEmpty()
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisIsRequired)
            
            .MinimumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignSynopsysMinimumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMinimumLengthNotReached)
            
            .MaximumLength(Common.Validation.RuleConstants.ValidationRulesConstants.CampaignSynopsysMaximumLength)
            .WithMessage(Common.Validation.RuleFailureMessages.RuleFailureMessages.CampaignSynopsisMaximumLengthExceeded);
    }
}