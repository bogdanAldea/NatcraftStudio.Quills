using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Domain.__Common.Identifiers;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService
{
    public async Task<Result<IReadOnlyCollection<AccountResponse>>> GetAccountsByIdentityIdsAsync(
        AccountsRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var identityIds = request.IdentityIds
                .Select(id => new UserIdentityId(id))
                .ToList();

            var accounts = await _systemDbContext.Accounts
                .Where(account => identityIds.Contains(account.UserIdentityId))
                .Select(account => _accountConverter.From(account))
                .ToListAsync(cancellationToken);
            
            return Result<IReadOnlyCollection<AccountResponse>>.Success(
                Payload<IReadOnlyCollection<AccountResponse>>.Create(accounts, ""));
        }
        catch (Exception e)
        {
            return Result<IReadOnlyCollection<AccountResponse>>.Failure(
                Error.InternalServerError(e.Message));
        }
    }
}