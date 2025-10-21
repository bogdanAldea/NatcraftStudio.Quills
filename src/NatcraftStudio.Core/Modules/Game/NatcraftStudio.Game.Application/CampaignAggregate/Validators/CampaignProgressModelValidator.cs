using FluentValidation;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Domain.Campaigns.Validations;

namespace NatcraftStudio.Game.Application.Campaigns.Validators;

public class CampaignProgressModelValidator : BaseValidator<CampaignProgressModel>
{
    public CampaignProgressModelValidator()
    {
        RuleFor(model => model.Title)
            .NotEmpty()
                .WithMessage(CampaignValidationMessages.Title.IsRequiredMessage)
            .MinimumLength(CampaignValidationConstants.Title.MinLength)
                .WithMessage(CampaignValidationMessages.Title.MinLengthNotReachedMessage)
            .MaximumLength(CampaignValidationConstants.Title.MaxLength)
                .WithMessage(CampaignValidationMessages.Title.MaxLengthExceededMessage);
        
        RuleFor(model => model.Synopsys)
            .NotEmpty()
                .WithMessage(CampaignValidationMessages.Synopsys.IsRequiredMessage)
            .MinimumLength(CampaignValidationConstants.Synopsys.MinLength)
                .WithMessage(CampaignValidationMessages.Synopsys.IsRequiredMessage)
            .MaximumLength(CampaignValidationConstants.Synopsys.MaxLength)
                .WithMessage(CampaignValidationMessages.Synopsys.MaxLengthExceededMessage);

        RuleFor(model => model.Picture)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Picture.IsRequiredMessage);
        
        RuleFor(model => model.Mode)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Mode.IsRequiredMessage)
            .IsInEnum()
            .WithMessage(CampaignValidationMessages.Mode.NotValidEnumMessage);
        
        RuleFor(model => model.Publication)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Publication.IsRequiredMessage)
            .IsInEnum()
            .WithMessage(CampaignValidationMessages.Publication.NotValidEnumMessage);
    }
}