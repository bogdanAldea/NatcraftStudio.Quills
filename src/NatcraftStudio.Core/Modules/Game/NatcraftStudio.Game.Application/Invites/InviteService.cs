using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Contracts.Invites.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Invites.Entities;
using NatcraftStudio.Game.Domain.Invites.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Application.Invites;

public partial class InviteService : IInvitesService
{
    protected readonly IInviteRepository _inviteRepository;
    private readonly IPlayerRepository _playerRepository;
    protected readonly UnitOfWork<IGameDbContext> _unitOfWork;
    protected readonly IGameDbContext _context;
    protected readonly IUserSessionService _userSessionService;

    public InviteService(
        IInviteRepository inviteRepository, 
        IPlayerRepository playerRepository, 
        UnitOfWork<IGameDbContext> unitOfWork, 
        IGameDbContext context, 
        IUserSessionService userSessionService)
    {
        _inviteRepository = inviteRepository;
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _userSessionService = userSessionService;
    }

    private async Task<Domain.Campaigns.Entities.Campaign?> GetCampaign(Guid campaignId, CancellationToken cancellationToken)
    {
        return await _context.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == new CampaignId(campaignId), cancellationToken);
    }
    
    private async Task<Invite?> GetInvite(Guid inviteId, CancellationToken cancellationToken)
    {
        return await _context.Invites
            .SingleOrDefaultAsync(invite => invite.Id == new InviteId(inviteId), cancellationToken);
    }

    private Result<Guid> NotFoundFailure(string message)
    {
        return Result<Guid>.Failure(Error.NotFoundError(message));
    }
}