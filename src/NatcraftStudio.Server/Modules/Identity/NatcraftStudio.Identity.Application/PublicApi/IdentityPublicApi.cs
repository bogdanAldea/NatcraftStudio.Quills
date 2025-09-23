using NatcraftStudio.Identity.Application.Interfaces.Context;
using NatcraftStudio.Identity.Contracts;
using NatcraftStudio.Identity.Contracts.Responses;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Identity.Application.PublicApi;

public class IdentityPublicApi : IIdentityPublicApi
{
    private readonly IIdentityDbContext _context;
    private readonly IUserSessionService _sessionService;

    public IdentityPublicApi(IIdentityDbContext context, IUserSessionService sessionService)
    {
        _context = context;
        _sessionService = sessionService;
    }

    public async Task<AccountResponse?> GetAccountOfCurrentUser(CancellationToken cancellationToken)
    {
        var identityId = _sessionService.GetLogInIdentity();
        var account = await _context.GetAccountByLoginId(identityId, cancellationToken);

        return account is not null
            ? new AccountResponse
            {
                Id = account.Id.Value,
                FirstName = account.FirstName,
                LastName = account.LastName ?? string.Empty,
                Email = account.Email,
                Initials = account.Initials,
            }
            : null;
    }

    public async Task<IReadOnlyCollection<PlayerResponse>> GetPlayerProfilesOfAccount(CancellationToken cancellationToken)
    {
        var identityId = _sessionService.GetLogInIdentity();
        
        var account = await _context.GetAccountByLoginId(identityId, cancellationToken);
        
        var players = account.Players
            .Select(player => new PlayerResponse
            {
                Id = player.Id.Value,
                AccountId = player.AccountId.Value,
                CampaignId = player.CampaignId.Value,
            })
            .ToList();
        
        return players;
    }
}