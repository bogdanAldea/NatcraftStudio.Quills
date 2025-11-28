using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Domain.__Common.Identifiers;
using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Application.Accounts.Services;

public partial class AccountService
{
    public async Task<Result<AccountResponse>> CreateAccountAsync(
        AccountRequest accountRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());
            var email = _userSessionService.GetEmail();
            
            var account = Account.Create(identityId, accountRequest.FirstName, accountRequest.LastName, email);

            _accountRepository.CreateAccount(account);
            await _systemUnitOfWork.SaveChangesAsync(cancellationToken);

            var response = _accountConverter.From(account);
            
            return Result<AccountResponse>.Success(
                Payload<AccountResponse>.Create(response, "Account created successfully."));
        }
        catch (Exception e)
        {
            return Result<AccountResponse>.Failure(
                Error.InternalServerError(e.Message));
        }
    }
}