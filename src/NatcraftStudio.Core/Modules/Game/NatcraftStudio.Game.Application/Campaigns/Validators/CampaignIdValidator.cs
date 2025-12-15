using FluentValidation;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Validations;
using NatcraftStudio.Game.Domain.Campaigns.Validations.Campaigns;

namespace NatcraftStudio.Game.Application.Campaigns.Validators;

public class CampaignIdValidator : BaseValidator<CampaignId>
{
    public CampaignIdValidator()
    {
        RuleFor(id => id.Value)
            .NotEmpty()
            .WithMessage(CampaignValidationMessages.Id.IsRequiredMessage);
    }
}