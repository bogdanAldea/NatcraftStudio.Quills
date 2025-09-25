using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;

namespace NatcraftStudio.Infrastructure.Internal.IdentityModule;

public interface IIdentityInternalContext
{
    Task<AccountInternalResponse?> GetAccountOfCurrentUser(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<PlayerInternalResponse>> GetPlayerProfilesOfAccount(CancellationToken cancellationToken);
}