using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleConstants;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleFailureMessages;
using NatcraftStudio.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Campaign.Domain.Validators;

public class CampaignValidator : AbstractDomainValidation<Entities.Campaign>
{
    public CampaignValidator()
    {
        RuleFor(campaign => campaign.Id)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.FolderCampaignIdIsRequired);

        RuleFor(campaign => campaign.Title)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.CampaignTitleIsRequired)
            
            .MinimumLength(ValidationRulesConstants.CampaignTitleMinimumLength)
            .WithMessage(RuleFailureMessages.CampaignTitleMinimumLengthNotReached)
            
            .MaximumLength(ValidationRulesConstants.CampaignTitleMaximumLength)
            .WithMessage(RuleFailureMessages.CampaignTitleMaximumLengthExceeded);
        
        RuleFor(campaign => campaign.Synopsis)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.CampaignSynopsisIsRequired)
            
            .MinimumLength(ValidationRulesConstants.CampaignSynopsysMinimumLength)
            .WithMessage(RuleFailureMessages.CampaignSynopsisMinimumLengthNotReached)
            
            .MaximumLength(ValidationRulesConstants.CampaignSynopsysMaximumLength)
            .WithMessage(RuleFailureMessages.CampaignSynopsisMaximumLengthExceeded);
    }
}