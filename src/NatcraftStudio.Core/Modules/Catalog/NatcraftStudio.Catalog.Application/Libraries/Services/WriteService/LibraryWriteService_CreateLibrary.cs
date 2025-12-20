using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<Guid>> CreateLibrary(LibraryRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var createdLibrary = CreateLibrary(request);
            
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
}