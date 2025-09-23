using NatcraftStudio.Identity.Contracts.Responses;

namespace NatcraftStudio.Identity.Contracts;

public interface IIdentityPublicApi
{
    Task<AccountResponse?> GetAccountOfCurrentUser(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<PlayerResponse>> GetPlayerProfilesOfAccount(CancellationToken cancellationToken);
}