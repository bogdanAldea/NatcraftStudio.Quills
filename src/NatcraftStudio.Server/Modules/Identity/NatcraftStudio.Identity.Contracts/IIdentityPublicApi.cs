using NatcraftStudio.Identity.Contracts.Responses;

namespace NatcraftStudio.Identity.Contracts;

public interface IIdentityPublicApi
{
    Task<AccountResponse?> GetAccountOfCurrentUser(CancellationToken cancellationToken);
}