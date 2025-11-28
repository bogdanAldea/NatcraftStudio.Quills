using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Domain.__Common.Identifiers;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService
{
    public async Task<Result<bool>> VerifyAccountFirstLoginAsync(CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var account = await _systemDbContext.Accounts
                .AsNoTracking()
                .SingleOrDefaultAsync(account => account.UserIdentityId == identityId, cancellationToken);
            
            var hasFirstLogin = account?.HasFirstLogin ?? false;
            
            return Result<bool>.Success(
                Payload<bool>.Create(hasFirstLogin, "Checked account first login successfully"));
        }
        catch (Exception e)
        {
            return Result<bool>.Failure(Error.InternalServerError(e.Message));
        }
    }
}