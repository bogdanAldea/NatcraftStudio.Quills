using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Domain.__Common.Identifiers;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService
{
    public async Task<Result<AccountResponse?>> GetAccountAsync(CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var account = await _systemDbContext.Accounts
                .AsNoTracking()
                .SingleOrDefaultAsync(account => account.UserIdentityId == identityId, cancellationToken);
            
            var response = account != null ? _accountConverter.From(account) : null;
            
            return Result<AccountResponse?>.Success(
                Payload<AccountResponse?>.Create(response, "Account created successfully."));
        }
        catch (Exception e)
        {
            return Result<AccountResponse?>.Failure(Error.InternalServerError(e.Message));
        }
    }
}