using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Application.Accounts.Converters;

public class AccountConverter : IAccountConverter
{
    public AccountResponse From(Account account)
    {
        return new AccountResponse
        {
            Id = account.Id.Value,
            UserIdentityId = account.UserIdentityId.Value,
            FirstName = account.FirstName,
            LastName = account.LastName,
            Email = account.Email,
            Initials = account.Initials,
        };
    }
}