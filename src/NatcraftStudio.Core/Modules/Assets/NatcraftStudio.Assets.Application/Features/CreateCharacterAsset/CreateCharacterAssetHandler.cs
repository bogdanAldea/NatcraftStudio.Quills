using NatcraftStudio.Assets.Application.Interfaces;
using NatcraftStudio.Assets.Domain;
using NatcraftStudio.Assets.Domain.Assets.Entities;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Assets.Application.Features.CreateCharacterAsset;

public class CreateCharacterAssetHandler : IBaseCommandHandler<CreateCharacterAssetCommand, Guid>
{
    private readonly IAssetsDbContext _context;
    private readonly ITransactionManager _transactionManager;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IUserSessionService _userSessionService;

    public CreateCharacterAssetHandler(
        IAssetsDbContext context, 
        ITransactionManager transactionManager, 
        IOutboxWriter outboxWriter, 
        IUserSessionService userSessionService)
    {
        _context = context;
        _transactionManager = transactionManager;
        _outboxWriter = outboxWriter;
        _userSessionService = userSessionService;
    }

    public async Task<Result<Guid>> Handle(
        CreateCharacterAssetCommand request, 
        CancellationToken cancellationToken)
    {
        var userIdentifier = _userSessionService.GetLogInIdentity();

        await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var characterAsset = await Asset.CreateCharacterAsync(
                request.LibraryId,
                request.AssetDefinitionId,
                request.PropertyValues,
                userIdentifier,
                cancellationToken);

            await _context.CreateAssetAsync(characterAsset, cancellationToken);

            await _outboxWriter.WriteMessagesAsync(characterAsset.DomainEvents, cancellationToken);

            await _context.CommitSaveAsync(cancellationToken);

            await _transactionManager.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(characterAsset.Id.Value);
        }
        catch (DomainException exception)
        {
            await _transactionManager.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            await _transactionManager.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}