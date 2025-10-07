using FluentValidation;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleConstants;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleFailureMessages;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Campaign.Domain.Campaigns.Validators;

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

    public CampaignValidator ValidateUniqueGameMasterMember()
    {
        RuleFor(campaign => campaign.Members)
            .Must(members => members.All(member => member.Role != MemberRoleCode.GameMaster))
            .WithMessage(RuleFailureMessages.CampaignGameMasterUniqueFailure);
        
        return this;
    }

    public CampaignValidator ValidateUniquePlayerMember(string emailAddress)
    {
        RuleFor(campaign => campaign.Members)
            .Must(members => members.All(member => member.EmailAddress != emailAddress))
            .WithMessage(RuleFailureMessages.CampaignPlayerDuplicatedEmail);
        
        return this;
    }
}