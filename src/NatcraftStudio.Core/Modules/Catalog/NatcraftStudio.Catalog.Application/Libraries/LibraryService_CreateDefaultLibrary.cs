using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public async Task<Result<Guid>> CreateDefaultLibrary(LibraryRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var createdLibrary = CreateLibrary(request);
            var definitions = CreateAssetDefinitions(new CampaignId(request.CampaignId));
            
            CreateAssetTemplateForDefinitions(definitions);
            CreatePropertyDefinitions();
            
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