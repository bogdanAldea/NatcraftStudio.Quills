using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Repositories;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Catalog.Domain.Libraries.Repositories;
using NatcraftStudio.Catalog.Domain.Templates.Entities;
using NatcraftStudio.Catalog.Domain.Templates.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

namespace NatcraftStudio.Catalog.Application.Libraries;

public class LibraryService : ILibraryService
{
    private readonly ILibraryRepository _libraryRepository;
    private readonly IAssetDefinitionRepository _assetDefinitionRepository;
    private readonly IAssetTemplateRepository _assetTemplateRepository;
    private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
    private readonly UnitOfWork<ICatalogDbContext> _unitOfWork;

    public LibraryService(
        ILibraryRepository libraryRepository, 
        UnitOfWork<ICatalogDbContext> unitOfWork, 
        IPropertyDefinitionRepository propertyDefinitionRepository, 
        IAssetDefinitionRepository assetDefinitionRepository, 
        IAssetTemplateRepository assetTemplateRepository)
    {
        _libraryRepository = libraryRepository;
        _unitOfWork = unitOfWork;
        _propertyDefinitionRepository = propertyDefinitionRepository;
        _assetDefinitionRepository = assetDefinitionRepository;
        _assetTemplateRepository = assetTemplateRepository;
    }

    public async Task<Result<Guid>> CreateDefaultLibrary(NewLibraryRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var createdLibrary = CreateLibrary(request);
            var definitions = CreateAssetDefinitions(new CampaignId(request.CampaignId));
            
            CreateAssetTemplateForDefinitions(definitions);
            CreatePropertyDefinitions();
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                createdLibrary.Id.Value, "Library created successfully"));
        }
        catch (DomainInvariantException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }

        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }

    private Library CreateLibrary(NewLibraryRequest request)
    {
        var model = new LibraryBuildModel
        {
            CampaignId = new CampaignId(request.CampaignId),
            Name = request.Name,
            PublicationCode = (PublicationCode)request.PublicationCode,
            PrivacyCode = (PrivacyCode)request.PrivacyCode,
        };
        
        var library = Library.Create(model);
        return _libraryRepository.CreateLibrary(library);
    }

    private IReadOnlyCollection<AssetDefinition> CreateAssetDefinitions(CampaignId campaignId)
    {
        var assetDefinitions = AssetDefinition.CreateDefinitions(campaignId);
        _assetDefinitionRepository.CreateAssetDefinitions(assetDefinitions);
        
        return assetDefinitions;
    }

    private void CreateAssetTemplateForDefinitions(IReadOnlyCollection<AssetDefinition> assetDefinitions)
    {
        var assetTemplates = new List<AssetTemplate>();

        foreach (var definition in assetDefinitions)
        {
            var template = AssetTemplate.CreateSystemAssetTemplate(definition.Id, $"System {definition.Name}");
            assetTemplates.Add(template);
        }
        
        _assetTemplateRepository.CreateAssetTemplates(assetTemplates);
    }

    private void CreatePropertyDefinitions()
    {
        var properties =
            PropertyDefinition.CreateDefaultPropertyDefinitionsForAssetDefinition();
            
        _propertyDefinitionRepository.CreatePropertyDefinitions(properties);
    }
}