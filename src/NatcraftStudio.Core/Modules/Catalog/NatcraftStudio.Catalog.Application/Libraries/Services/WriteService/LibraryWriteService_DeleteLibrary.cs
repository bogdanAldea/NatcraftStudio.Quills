using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<bool>> DeleteLibrary(
        Guid libraryIdGuid, 
        CancellationToken cancellationToken)
    {
        try
        {
            var libraryId = new LibraryId(libraryIdGuid);

            var library = await GetLibraryByIdAsync(libraryId);
            
            if (library is null)
                return HandleNotFoundFailure<bool>("Library not found");

            var result = _libraryRepository.DeleteLibrary(library);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return HandleSuccess(result, "Library deleted successfully");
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