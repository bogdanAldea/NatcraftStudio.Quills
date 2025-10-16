using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.BuildModels;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Catalog.Domain.Libraries.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

namespace NatcraftStudio.Catalog.Application.Libraries;

public class LibraryService : ILibraryService
{
    private readonly ILibraryRepository _libraryRepository;
    private readonly UnitOfWork<ICatalogDbContext> _unitOfWork;

    public LibraryService(ILibraryRepository libraryRepository, UnitOfWork<ICatalogDbContext> unitOfWork)
    {
        _libraryRepository = libraryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> CreateLibrary(NewLibraryRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var model = new LibraryBuildModel
            {
                CampaignId = new CampaignId(request.CampaignId),
                Name = request.Name,
                PublicationCode = (PublicationCode)request.PublicationCode,
                PrivacyCode = (PrivacyCode)request.PrivacyCode,
            };

            var library = Library.Create(model);
            var created = _libraryRepository.CreateLibrary(library);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(created.Id.Value);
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
}