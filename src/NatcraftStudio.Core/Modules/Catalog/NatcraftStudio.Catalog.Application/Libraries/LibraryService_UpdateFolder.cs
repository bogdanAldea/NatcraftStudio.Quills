using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public async Task<Result<Guid>> UpdateFolder(
        Guid libraryIdGuid, 
        Guid folderIdGuid,
        FolderRequest request, 
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var libraryId = new LibraryId(libraryIdGuid);
            var folderId = new FolderId(folderIdGuid);
            
            var library = await GetLibraryWithFoldersByIdAsync(libraryId);
            
            if (library is null)
                return HandleNotFoundFailure<Guid>("Library not found.");
            
            var buildModel = new FolderBuildModel
            {
                LibraryId = library.Id,
                Name = request.Name,
                Permissions = request.Permissions
                    .Select(permission => new FolderPermissionBuildModel
                    {
                        MemberId = new MemberId(permission.MemberId),
                        PermissionCode = (FolderPermissionCode)permission.PermissionCode,
                    })
                    .ToList(),
            };
            
            library.UpdateFolder(folderId, buildModel);

            _libraryRepository.UpdateLibrary(library);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(libraryIdGuid, "Folder updated successfully.");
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