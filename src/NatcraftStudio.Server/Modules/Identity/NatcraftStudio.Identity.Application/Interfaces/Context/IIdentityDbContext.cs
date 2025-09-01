using NatcraftStudio.Identity.Domain.Accounts;

namespace NatcraftStudio.Identity.Application.Interfaces.Context;

public interface IIdentityDbContext
{
    Task<Account?> GetAccountByLoginId(string loginId, CancellationToken cancellationToken);
    
    Task<Account> CreateNewAccount(Account account, CancellationToken cancellationToken);
}