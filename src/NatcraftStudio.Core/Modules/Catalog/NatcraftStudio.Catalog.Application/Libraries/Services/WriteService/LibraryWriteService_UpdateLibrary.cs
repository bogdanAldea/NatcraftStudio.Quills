using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<Guid>> UpdateLibrary(
        Guid libraryIdGuid,
        LibraryRequest request, 
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var libraryId = new LibraryId(libraryIdGuid);

            var library = await _context.Libraries
                .SingleOrDefaultAsync(library => library.Id == libraryId, cancellationToken);
            
            if (library is null)
                return Result<Guid>.Failure(
                    Error.NotFoundError("Library was not found."));

            var userIdentity = new UserIdentityId(_userSessionService.GetLogInIdentity());
            
            var buildModel = new LibraryBuildModel
            {
                Name = request.Name,
                CreatedByUser = userIdentity,
                CampaignId = new CampaignId(request.CampaignId),
                LibraryPublicationCode = (LibraryPublicationCode)request.PublicationCode,
                LibraryPrivacyCode = (LibraryPrivacyCode)request.PrivacyCode,
                AllowedAssets = request.AllowedAssets
                    .Select(asset => new AllowedAssetBuildModel
                    {
                        AssetCode = (AssetCode)asset.AssetCode.Value,
                    })
                    .ToList()
            };

            library.Update(buildModel);
            _libraryRepository.UpdateLibrary(library);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(libraryIdGuid, "Library updated successfully."));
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
}