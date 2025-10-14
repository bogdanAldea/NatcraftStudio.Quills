using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Library.Domain.Assets.Entities;
using NatcraftStudio.Library.Domain.Assets.Repositories;

namespace NatcraftStudio.Library.Application.Feature.Assets.CreateCharacterAsset;

public class CreateCharacterAssetHandler : IBaseCommandHandler<CreateCharacterAssetCommand, Guid>
{
    private readonly IAssetRepository _assetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserSessionService _userSessionService;

    public CreateCharacterAssetHandler(
        IAssetRepository assetRepository, 
        IUnitOfWork unitOfWork, 
        IUserSessionService userSessionService)
    {
        _assetRepository = assetRepository;
        _unitOfWork = unitOfWork;
        _userSessionService = userSessionService;
    }

    public async Task<Result<Guid>> Handle(
        CreateCharacterAssetCommand request, 
        CancellationToken cancellationToken)
    {
        var userIdentifier = _userSessionService.GetLogInIdentity();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var characterAsset = Asset.CreateCharacter(
                request.LibraryId,
                request.AssetDefinitionId,
                request.PropertyValues,
                userIdentifier,
                cancellationToken);

            _assetRepository.CreateAsset(characterAsset);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(characterAsset.Id.Value);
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