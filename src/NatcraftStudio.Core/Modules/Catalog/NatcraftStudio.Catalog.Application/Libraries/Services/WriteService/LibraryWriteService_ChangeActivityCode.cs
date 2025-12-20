using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<Guid>> ChangeActivityCode(
        Guid libraryIdGuid, 
        LibraryActivityRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var libraryId = new LibraryId(libraryIdGuid);

            var library = await GetLibraryByIdAsync(libraryId);
            
            if (library is null)
                return HandleNotFoundFailure<Guid>("Library not found");
            
            library.ChangeActivityCode((LibraryActivityCode)request.ActivityCode);
            
            _libraryRepository.UpdateLibrary(library);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(libraryIdGuid, "Library activity code changed successfully.");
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