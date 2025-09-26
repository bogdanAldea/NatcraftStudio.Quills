using System.Data;
using FluentValidation;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleFailureMessages;
using NatcraftStudio.Quills.Domain.Entities.FolderItems;
using NatcraftStudio.Quills.Domain.Entities.Folders;
using NatcraftStudio.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Quills.Domain.Validators;

public class FolderValidator : AbstractDomainValidation<Folder> 
{
    public FolderValidator()
    {
        RuleFor(folder => folder.Id)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.FolderIdIsRequired);
        
        RuleFor(folder => folder.CampaignId)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.FolderCampaignIdIsRequired);

        RuleFor(folder => folder.Name)
            .NotEmpty()
            .WithMessage(RuleFailureMessages.FolderNameIsRequired);
    }

    public FolderValidator ValidateUniqueAssets(FolderItem incoming)
    {
        RuleFor(folder => folder.Assets)
            .Must(assets => assets.All(asset => asset.Id != incoming.Id))
            .WithMessage(RuleFailureMessages.DuplicatedAssetsInFolderNotAllowed);
        
        return this;
    }
}