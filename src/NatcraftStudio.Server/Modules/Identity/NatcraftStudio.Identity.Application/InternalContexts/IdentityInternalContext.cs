using NatcraftStudio.Identity.Application.Interfaces.Context;
using NatcraftStudio.Infrastructure.Internal.IdentityModule;
using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Identity.Application.InternalContexts;

public class IdentityInternalContext : IIdentityInternalContext
{
    private readonly IIdentityDbContext _context;
    private readonly IUserSessionService _sessionService;

    public IdentityInternalContext(IIdentityDbContext context, IUserSessionService sessionService)
    {
        _context = context;
        _sessionService = sessionService;
    }

    public async Task<AccountInternalResponse?> GetAccountOfCurrentUser(CancellationToken cancellationToken)
    {
        var identityId = _sessionService.GetLogInIdentity();
        var account = await _context.GetAccountByLoginId(identityId, cancellationToken);

        return account is not null
            ? new AccountInternalResponse
            {
                Id = account.Id.Value,
                FirstName = account.FirstName,
                LastName = account.LastName ?? string.Empty,
                Email = account.Email,
                Initials = account.Initials,
            }
            : null;
    }

    public async Task<IReadOnlyCollection<PlayerInternalResponse>> GetPlayerProfilesOfAccount(CancellationToken cancellationToken)
    {
        var identityId = _sessionService.GetLogInIdentity();
        
        var account = await _context.GetAccountByLoginId(identityId, cancellationToken);
        
        var players = account.Players
            .Select(player => new PlayerInternalResponse
            {
                Id = player.Id.Value,
                AccountId = player.AccountId.Value,
                CampaignId = player.CampaignId.Value,
            })
            .ToList();
        
        return players;
    }
}