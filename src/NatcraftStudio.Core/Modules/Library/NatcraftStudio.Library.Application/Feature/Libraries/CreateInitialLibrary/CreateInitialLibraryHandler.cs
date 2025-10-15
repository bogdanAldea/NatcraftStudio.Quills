using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.Definitions.Entities;
using NatcraftStudio.Library.Domain.Definitions.Repositories;
using NatcraftStudio.Library.Domain.Libraries.BuildModels;
using NatcraftStudio.Library.Domain.Libraries.Enums;
using NatcraftStudio.Library.Domain.Libraries.Repositories;

namespace NatcraftStudio.Library.Application.Feature.Libraries.CreateInitialLibrary;

public class CreateInitialLibraryHandler : IBaseCommandHandler<CreateInitialLibraryCommand, Guid>
{
    private readonly ILibraryRepository _libraryRepository;
    private readonly IAssetDefinitionRepository _assetDefinitionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInitialLibraryHandler(
        ILibraryRepository libraryRepository, 
        IAssetDefinitionRepository assetDefinitionRepository, 
        IUnitOfWork unitOfWork)
    {
        _libraryRepository = libraryRepository;
        _assetDefinitionRepository = assetDefinitionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateInitialLibraryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            CreateAssetDefinitions(new CampaignId(request.CampaignId));
            var library = CreateLibrary(new CampaignId(request.CampaignId));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(library.Id.Value);
        }
        catch (DomainException exception)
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

    private Domain.Libraries.Entities.Library CreateLibrary(CampaignId campaignId)
    {
        var model = new LibraryBuildModel
        {
            CampaignId = campaignId,
            Name = "Untitled Library",
            PrivacyCode = PrivacyCode.Private,
            PublicationCode = PublicationCode.ToDraft
        };

        var library = Domain.Libraries.Entities.Library.Create(model);
        _libraryRepository.CreateLibrary(library);
        
        return library;
    }

    private void CreateAssetDefinitions(CampaignId campaignId)
    {
        var definitions = AssetDefinition.CreateDefinitions(campaignId);
        _assetDefinitionRepository.CreateAssetDefinitions(definitions);
    }
}