using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.BuildModels;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Assets.ValueObjects;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Assets.Services.WriteService;

public partial class AssetWriteService
{
    public async Task<Result<Guid>> CreateAssetAsync(AssetRequest request, CancellationToken cancellationToken)
    {
        await _catalogUnitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            await _assetAggregateValidator.ValidateAssetRequest(request);
            var pictureBlob = await _fileStorageService.PrepareBlob(request.PictureFile!, cancellationToken);
            
            var assetDefinition = await _catalogDbContext.AssetDefinitions
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    definition => definition.Id == new AssetDefinitionId(request.AssetDefinitionId), 
                    cancellationToken);

            if (assetDefinition is null)
                return HandleNotFoundFailure<Guid>(
                    $"Asset definition with id {request.AssetDefinitionId} not found");

            var creatorIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity()); 
            
            var buildModel = new AssetBuildModel
            {
                Name = request.Name,
                Tags = request.Tags,
                Publication = (AssetPublicationCode)request.Publication,
                AssetCode = assetDefinition.AssetCode,
                PictureUrl = pictureBlob.Url,
                CreatorId = creatorIdentityId,
                LibraryId = new LibraryId(request.LibraryId),
                AssetDefinitionId = new AssetDefinitionId(request.AssetDefinitionId),
                AssetTemplateId = new AssetTemplateId(request.AssetTemplateId)
            };

            var asset = Asset.Create(buildModel);
            var createdAsset = _assetRepository.CreateAsset(asset);
            
            await _catalogUnitOfWork.SaveChangesAsync(cancellationToken);
            await _catalogUnitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(createdAsset.Id.Value, $"Asset created successfully.");
        }
        catch (DomainInvariantException exception)
        {
            await _catalogUnitOfWork.RollBackTransactionAsync(cancellationToken);
            return HandleValidationFailed<Guid>(exception);
        }
        catch (Exception exception)
        {
            await _catalogUnitOfWork.RollBackTransactionAsync(cancellationToken);
            return HandleInternalServerError<Guid>(exception);
        }
    }
}