using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Players.CreateCharacterForPlayer;

public class CreateCharacterForPlayerHandler : IBaseCommandHandler<CreateCharacterForPlayerCommand, Guid>
{
    private readonly ICampaignDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCharacterForPlayerHandler(
        ICampaignDbContext context, 
        IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCharacterForPlayerCommand request, CancellationToken cancellationToken)
    {
        var playerToAddCharacterTo =
            await _context.Players.SingleOrDefaultAsync(player => player.UserIdentity == request.UserIdentity, cancellationToken);

        if (playerToAddCharacterTo is null)
            return Result<Guid>.Failure(Error.NotFoundError($"Player with identity {request.UserIdentity} not found."));
        
        var campaign = await _context.Campaigns
            .Include(campaign => campaign.Members)
            .SingleOrDefaultAsync(campaign => campaign.Members.Any(member => member.Id == playerToAddCharacterTo.MemberId), cancellationToken);
        
        if (campaign is null)
            return Result<Guid>.Failure(Error.NotFoundError($"Campaign for player with identity {request.UserIdentity} not found."));
        
        var member = campaign.Members.Single(member => member.Id == playerToAddCharacterTo.MemberId);
        
        if (member.Role == MemberRoleCode.GameMaster)
            return Result<Guid>.Success(Guid.Empty);
        
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var character = await Character.CreateAsync(
                playerToAddCharacterTo.Id,
                request.UserIdentity,
                cancellationToken);

            playerToAddCharacterTo.AddCharacter(character);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(character.Id.Value);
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