using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;

public abstract class BaseInviteStatusChangeHandler<TBaseInviteCommand> : IBaseCommandHandler<TBaseInviteCommand, Guid>
    where TBaseInviteCommand : BaseInviteStatusChangeCommand
{
    protected readonly ICampaignDbContext _context;
    protected readonly ITransactionManager _transactionManager;

    protected BaseInviteStatusChangeHandler(ICampaignDbContext context, ITransactionManager transactionManager)
    {
        _context = context;
        _transactionManager = transactionManager;
    }

    protected abstract Task HandleInvitationModifiedStatus(
        Domain.Campaigns.Entities.Campaign campaign, 
        Invite inviteToAccept,
        CancellationToken cancellationToken);

    public async Task<Result<Guid>> Handle(TBaseInviteCommand request, CancellationToken cancellationToken)
    {
        Domain.Campaigns.Entities.Campaign? campaign = 
            await _context.GetCampaignByIdAsync(request.CampaignId, cancellationToken);
        
        if (campaign is null)
            return Result<Guid>.Failure(Error.NotFoundError("Campaign not found."));
        
        Invite? invite = await _context.GetInviteByIdAsync(request.InviteId, cancellationToken);
        
        if (invite is null)
            return Result<Guid>.Failure(Error.NotFoundError("Invite not found."));

        await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            await HandleInvitationModifiedStatus(campaign, invite, cancellationToken);

            await _context.Save(cancellationToken);

            return Result<Guid>.Success(Guid.NewGuid());
        }

        catch (DomainException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }

        catch (Exception exception)
        {
            await _transactionManager.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}