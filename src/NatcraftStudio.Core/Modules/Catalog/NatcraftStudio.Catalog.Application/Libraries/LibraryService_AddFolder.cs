using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public async Task<Result<Guid>> AddFolder(Guid libraryIdGuid, FolderRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var libraryId = new LibraryId(libraryIdGuid);

            var library = await GetLibraryWithFoldersByIdAsync(libraryId);
            
            if (library is null)
                return HandleNotFoundFailure<Guid>("Library not found");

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
            
            library.AddFolder(buildModel);
            
            _libraryRepository.UpdateLibrary(library);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(libraryIdGuid, "Folder added successfully");
        }
        catch (DomainInvariantException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return HandleValidationFailure<Guid>(exception);
        }

        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return HandleInternalServerFailure<Guid>(exception);
        }
    }
}