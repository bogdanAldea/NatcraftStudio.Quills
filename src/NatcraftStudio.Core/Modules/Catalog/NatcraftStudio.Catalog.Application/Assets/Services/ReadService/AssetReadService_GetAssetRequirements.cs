using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Responses;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Validations.Assets;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Catalog.Domain.Templates.Entities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Assets.Services.ReadService;

public partial class AssetReadService
{
    public async Task<Result<AssetRequirementResponse>> GetAssetRequirementsAsync(
        AssetRequirementRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            
            var assetId = new AssetId(request.AssetId ?? Guid.Empty);
            var campaignId = new CampaignId(request.CampaignId);
            
            var assetToEdit = await _catalogDbContext.Assets
                .SingleOrDefaultAsync(campaign => campaign.Id == assetId, cancellationToken);
            
            var definitions = await _catalogDbContext.AssetDefinitions
                .Where(library => library.CampaignId == campaignId)
                .ToListAsync(cancellationToken);

            var definitionsIds = definitions.Select(definition => definition.Id).ToList();

            var templates = await _catalogDbContext.AssetTemplates
                .Where(template => definitionsIds.Contains(template.AssetDefinitionId))
                .ToListAsync(cancellationToken);

            var requirements = new AssetRequirementResponse
            {
                NameRequirement = GetNameRequirement(assetToEdit),
                PictureRequirement = GetPictureRequirement(assetToEdit),
                TagsRequirement = GetTagsRequirement(assetToEdit),
                PublicationRequirement = GetPublicationRequirement(assetToEdit),
                AssetDefinitionRequirement = GetDefinitionRequirement(assetToEdit, definitions, cancellationToken),
                AssetTemplateRequirement = GetTemplateRequirement(assetToEdit, templates, cancellationToken),
                LibraryRequirement = await GetLibraryRequirement(assetToEdit, campaignId, cancellationToken),
            };
            
            return HandleSuccess(requirements, "Asset requirements retrieved successfully");
        }
        catch (Exception e)
        {
            return HandleInternalServerError<AssetRequirementResponse>(e.Message);
        }
    }
    
    private StringPropertyRequirement GetNameRequirement(Asset? asset)
    {
        var requirement = new StringPropertyRequirement()
            .Required(AssetValidationMessages.Name.IsRequiredMessage)
            .WithMinimumLength(
                AssetValidationConstants.Name.MinLength,
                AssetValidationMessages.Name.MinLengthNotReachedMessage)
            .WithMaximumLength(
                AssetValidationConstants.Name.MaxLength,
                AssetValidationMessages.Name.MaxLengthExceededMessage);
        
        if (asset is not null)
            requirement.WithValue(asset.Name);
        
        return requirement;
    }
    
    private ChipPropertyRequirement<string> GetTagsRequirement(Asset? asset)
    {
        var requirement = new ChipPropertyRequirement<string>()
            .Required(AssetValidationMessages.Tags.IsRequiredMessage);
        
        if (asset is not null)
            requirement.WithValue(asset.Tags.Select(tag => tag.Value).ToList());
        
        return requirement;
    }
    
    private FilePropertyRequirement GetPictureRequirement(Asset? asset)
    {
        var requirement = new FilePropertyRequirement()
            .Required(AssetValidationMessages.Picture.IsRequiredMessage);
        
        if (asset is not null) 
            requirement = new FilePropertyRequirement()
                .WithUrl($"{_fileStorageService.GetLocation()}{asset.PictureUrl}");
        
        return requirement;
    }
    
    private CollectionPropertyRequirement<IntVerbose> GetPublicationRequirement(Asset? asset)
    {
        var options = Asset.PublicationCodes
            .Select(publication => _assetAggregateConverter.From(publication))
            .ToList();
        
        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(AssetValidationMessages.Publication.IsRequiredMessage)
            .WithOptions(options);
        
        if (asset is not null)
        {
            var publication = Asset.PublicationCodes
                .Single(code => code.Value == asset.PublicationCode);
            
            modeRequirement.WithValue(_assetAggregateConverter.From(publication));
        }
        
        return modeRequirement;
    }

    private async Task<CollectionPropertyRequirement<LibraryRequirementOption>> GetLibraryRequirement(
        Asset? asset, 
        CampaignId campaignId,
        CancellationToken cancellationToken)
    {
        var libraries = await _catalogDbContext.Libraries
            .Where(library => library.CampaignId == campaignId)
            .Where(library => library.ActivityCode == LibraryActivityCode.Active)
            .ToListAsync(cancellationToken);

        var options = libraries
            .Select(library => new LibraryRequirementOption
            {
                Id = library.Id.Value,
                Data = new LibraryOption
                {
                    LibraryId = library.Id.Value,
                    Name = library.Name
                }
            })
            .ToList();
        
        var requirement = new CollectionPropertyRequirement<LibraryRequirementOption>()
            .Required(AssetValidationMessages.LibraryId.IsRequiredMessage)
            .WithOptions(options);

        if (asset is not null)
        {
            var selectedOption = libraries
                .Single(library => asset.LibraryId == library.Id);
            
            requirement.WithValue(new LibraryRequirementOption
            {
                Id = selectedOption.Id.Value, 
                Data = new LibraryOption
                {
                    LibraryId = selectedOption.Id.Value,
                    Name = selectedOption.Name
                }
            });
        }
        
        return requirement;
    }
    
    private CollectionPropertyRequirement<AssetDefinitionRequirementOption> GetDefinitionRequirement(
        Asset? asset, 
        IReadOnlyCollection<AssetDefinition> definitions,
        CancellationToken cancellationToken)
    {
        var options = definitions
            .Select(definition => new AssetDefinitionRequirementOption
            {
                Id = definition.Id.Value,
                Data = new AssetDefinitionOption
                {
                    DefinitionId = definition.Id.Value,
                    Name = definition.Name,
                    AssetCode = (int)definition.AssetCode
                }
            })
            .ToList();
        
        var requirement = new CollectionPropertyRequirement<AssetDefinitionRequirementOption>()
            .Required(AssetValidationMessages.LibraryId.IsRequiredMessage)
            .WithOptions(options);

        if (asset is not null)
        {
            var selectedOption = definitions
                .Single(definition => asset.AssetDefinitionId == definition.Id);
            
            requirement.WithValue(new AssetDefinitionRequirementOption
            {
                Id = selectedOption.Id.Value, 
                Data = new AssetDefinitionOption
                {
                    DefinitionId = selectedOption.Id.Value,
                    Name = selectedOption.Name,
                    AssetCode = (int)selectedOption.AssetCode
                }
            });
        }
        
        return requirement;
    }
    private CollectionPropertyRequirement<AssetTemplateRequirementOption> GetTemplateRequirement(
        Asset? asset, 
        IReadOnlyCollection<AssetTemplate> templates,
        CancellationToken cancellationToken)
    {
        var options = templates
            .Select(template => new AssetTemplateRequirementOption
            {
                Id = template.Id.Value,
                Data = new AssetTemplateOption
                {
                    TemplateId = template.Id.Value,
                    DefinitionId = template.AssetDefinitionId.Value,
                    Name = template.Name,
                }
            })
            .ToList();
        
        var requirement = new CollectionPropertyRequirement<AssetTemplateRequirementOption>()
            .Required(AssetValidationMessages.LibraryId.IsRequiredMessage)
            .WithOptions(options);

        if (asset is not null)
        {
            var selectedOption = templates
                .Single(template => asset.AssetTemplateId == template.Id);
            
            requirement.WithValue(new AssetTemplateRequirementOption
            {
                Id = selectedOption.Id.Value, 
                Data = new AssetTemplateOption
                {
                    TemplateId = selectedOption.Id.Value,
                    DefinitionId = selectedOption.Id.Value,
                    Name = selectedOption.Name
                }
            });
        }
        
        return requirement;
    }
}