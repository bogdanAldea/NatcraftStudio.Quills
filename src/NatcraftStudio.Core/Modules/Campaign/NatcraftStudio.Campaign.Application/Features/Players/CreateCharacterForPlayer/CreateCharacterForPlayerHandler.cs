using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Players.CreateCharacterForPlayer;

public class CreateCharacterForPlayerHandler : IBaseCommandHandler<CreateCharacterForPlayerCommand, Guid>
{
    private readonly ICampaignDbContext _context;
    private readonly ITransactionManager _transactionManager;

    public CreateCharacterForPlayerHandler(
        ICampaignDbContext context, 
        ITransactionManager transactionManager)
    {
        _context = context;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid>> Handle(CreateCharacterForPlayerCommand request, CancellationToken cancellationToken)
    {
        var playerToAddCharacterTo =
            await _context.Players.SingleOrDefaultAsync(player => player.UserIdentity == request.UserIdentity, cancellationToken);

        if (playerToAddCharacterTo is null)
            return Result<Guid>.Failure(Error.NotFoundError($"Player with identity {request.UserIdentity} not found."));

        await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var character = await Character.CreateAsync(
                playerToAddCharacterTo.Id,
                request.UserIdentity,
                cancellationToken);

            await playerToAddCharacterTo.AddCharacter(character, cancellationToken);

            await _transactionManager.SaveChangesAsync(cancellationToken);
            await _transactionManager.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(character.Id.Value);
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