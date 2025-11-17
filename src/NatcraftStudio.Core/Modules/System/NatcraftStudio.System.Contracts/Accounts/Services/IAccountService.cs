using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;

namespace NatcraftStudio.System.Contracts.Accounts.Services;

public interface IAccountService
{
    Task<Result<bool>> VerifyAccountFirstLogin(CancellationToken cancellationToken);
    
    Task<Result<AccountResponse>> CreateAccount(
        AccountRequest accountRequest,
        CancellationToken cancellationToken);
}