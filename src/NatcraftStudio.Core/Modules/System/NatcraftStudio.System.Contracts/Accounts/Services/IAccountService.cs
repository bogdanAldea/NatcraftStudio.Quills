using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;

namespace NatcraftStudio.System.Contracts.Accounts.Services;

public interface IAccountService
{
    Task<Result<bool>> VerifyAccountFirstLoginAsync(
        CancellationToken cancellationToken);
    
    Task<Result<AccountRequirementResponse>> GetAccountRequirementAsync(
        CancellationToken cancellationToken);
    
    Task<Result<AccountResponse?>> GetAccountAsync(
        CancellationToken cancellationToken);
    
    Task<Result<IReadOnlyCollection<AccountResponse>>> GetAccountsByIdentityIdsAsync(
        AccountsRequest request, 
        CancellationToken cancellationToken);
    
    Task<Result<AccountResponse>> CreateAccountAsync(
        AccountRequest accountRequest,
        CancellationToken cancellationToken);
}