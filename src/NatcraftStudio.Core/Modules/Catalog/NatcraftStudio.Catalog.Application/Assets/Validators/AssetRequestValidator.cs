using FluentValidation;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Domain.Assets.Validations.Assets;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Catalog.Application.Assets.Validators;

public class AssetRequestValidator : BaseValidator<AssetRequest>
{
    public AssetRequestValidator()
    {
        RuleFor(asset => asset.Name)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.Name.IsRequiredMessage)
            .MinimumLength(AssetValidationConstants.Name.MinLength)
            .WithMessage(AssetValidationMessages.Name.MinLengthNotReachedMessage)
            .MaximumLength(AssetValidationConstants.Name.MaxLength)
            .WithMessage(AssetValidationMessages.Name.MaxLengthExceededMessage);

        RuleFor(asset => asset.PictureFile)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.Picture.IsRequiredMessage);

        RuleFor(asset => asset.Tags)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.Tags.IsRequiredMessage);
        
        RuleForEach(asset => asset.Tags)
            .MinimumLength(AssetValidationConstants.Tags.MinLength)
            .WithMessage(AssetValidationMessages.Tags.MinLengthNotReachedMessage)
            .MaximumLength(AssetValidationConstants.Tags.MaxLength)
            .WithMessage(AssetValidationMessages.Tags.MaxLengthExceededMessage);
        
        RuleFor(asset => asset.LibraryId)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.LibraryId.IsRequiredMessage);
        
        RuleFor(asset => asset.AssetDefinitionId)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.AssetDefinitionId.IsRequiredMessage);
        
        RuleFor(asset => asset.AssetTemplateId)
            .NotEmpty()
            .WithMessage(AssetValidationMessages.AssetTemplateId.IsRequiredMessage);
        
        RuleFor(asset => asset.Publication)
            .NotNull()
            .WithMessage(AssetValidationMessages.Publication.IsRequiredMessage);
    }
}