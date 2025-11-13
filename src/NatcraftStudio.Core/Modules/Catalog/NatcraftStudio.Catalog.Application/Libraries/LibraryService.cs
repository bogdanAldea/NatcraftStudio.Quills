using Microsoft.EntityFrameworkCore;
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

public partial class LibraryService : ILibraryService
{
    private readonly ILibraryRepository _libraryRepository;
    private readonly IAssetDefinitionRepository _assetDefinitionRepository;
    private readonly IAssetTemplateRepository _assetTemplateRepository;
    private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;
    private readonly ICatalogDbContext _context;

    public LibraryService(
        ILibraryRepository libraryRepository, 
        ICatalogUnitOfWork unitOfWork, 
        IPropertyDefinitionRepository propertyDefinitionRepository, 
        IAssetDefinitionRepository assetDefinitionRepository, 
        IAssetTemplateRepository assetTemplateRepository, 
        ICatalogDbContext context)
    {
        _libraryRepository = libraryRepository;
        _unitOfWork = unitOfWork;
        _propertyDefinitionRepository = propertyDefinitionRepository;
        _assetDefinitionRepository = assetDefinitionRepository;
        _assetTemplateRepository = assetTemplateRepository;
        _context = context;
    }

    private Library CreateLibrary(LibraryRequest request)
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

    private async Task<Library?> GetLibraryWithFoldersByIdAsync(LibraryId libraryId)
    {
        var library = await _context.Libraries
            .Include(library => library.Folders)
            .SingleOrDefaultAsync(library => library.Id == libraryId);
        
        return library;
    }
    
    private async Task<Library?> GetLibraryByIdAsync(LibraryId libraryId)
    {
        var library = await _context.Libraries
            .SingleOrDefaultAsync(library => library.Id == libraryId);
        
        return library;
    }

    private Result<T> HandleNotFoundFailure<T>(string message)
    {
        return Result<T>.Failure(
            Error.NotFoundError(message));
    }
    
    private Result<T> HandleInternalServerFailure<T>(Exception exception)
        => Result<T>.Failure(
            Error.InternalServerError(exception.Message, exception));
    
    private Result<T> HandleValidationFailure<T>(Exception exception)
        => Result<T>.Failure(
            Error.ValidationError(exception.Message, exception));
    
    private Result<T> HandleSuccess<T>(T data, string message)
        => Result<T>.Success(
            Payload<T>.Create(data, message));
}