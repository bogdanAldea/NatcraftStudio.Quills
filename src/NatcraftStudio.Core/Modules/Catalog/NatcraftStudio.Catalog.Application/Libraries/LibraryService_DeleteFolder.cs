using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public async Task<Result<bool>> DeleteFolder(
        Guid libraryIdGuid, 
        Guid folderIdGuid, 
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var libraryId = new LibraryId(libraryIdGuid);
            var folderId = new FolderId(folderIdGuid);

            var library = await GetLibraryWithFoldersByIdAsync(libraryId);
            
            if (library is null)
                return HandleNotFoundFailure<bool>("Library not found.");
            
            library.RemoveFolder(folderId);

            _libraryRepository.UpdateLibrary(library);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(true, "Folder deleted successfully.");
        }
        catch (DomainInvariantException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<bool>.Failure(Error.ValidationError(exception.Message, exception));
        }

        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<bool>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}