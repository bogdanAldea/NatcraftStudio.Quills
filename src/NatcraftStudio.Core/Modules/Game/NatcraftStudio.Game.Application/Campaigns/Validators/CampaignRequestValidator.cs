using FluentValidation;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.Campaigns.Validations;

namespace NatcraftStudio.Game.Application.Campaigns.Validators;

public class CampaignRequestValidator : BaseValidator<CampaignRequest>
{
    public CampaignRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Title.IsRequiredMessage)
            .MinimumLength(CampaignValidationConstants.Title.MinLength)
            .WithMessage(CampaignValidationMessages.Title.MinLengthNotReachedMessage)
            .MaximumLength(CampaignValidationConstants.Title.MaxLength)
            .WithMessage(CampaignValidationMessages.Title.MaxLengthExceededMessage);
        
        RuleFor(request => request.Synopsis)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Synopsis.IsRequiredMessage)
            .MinimumLength(CampaignValidationConstants.Synopsis.MinLength)
            .WithMessage(CampaignValidationMessages.Synopsis.MinLengthNotReachedMessage)
            .MaximumLength(CampaignValidationConstants.Synopsis.MaxLength)
            .WithMessage(CampaignValidationMessages.Synopsis.MaxLengthExceededMessage);

        RuleFor(request => request.Mode.Value)
            .NotNull()
            .WithMessage(CampaignValidationMessages.Mode.IsRequiredMessage);
            /*.IsInEnum()
            .WithMessage(CampaignValidationMessages.Mode.NotValidEnumMessage);*/

            RuleFor(request => request.Publication.Value)
                .NotNull()
                .WithMessage(CampaignValidationMessages.Publication.IsRequiredMessage);
            /*.IsInEnum()
            .WithMessage(CampaignValidationMessages.Publication.NotValidEnumMessage);*/

            RuleFor(request => request.GmMemberType.Value)
                .NotNull()
                .WithMessage(CampaignValidationMessages.GmMemberType.IsRequiredMessage);
            /*.IsInEnum()
            .WithMessage(CampaignValidationMessages.GmMemberType.NotValidEnumMessage);*/
    }
}