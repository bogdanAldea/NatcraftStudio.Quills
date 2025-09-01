using NatcraftStudio.Identity.Application.Interfaces.Converters;
using NatcraftStudio.Identity.Contracts;
using NatcraftStudio.Identity.Contracts.Responses;
using NatcraftStudio.Identity.Domain.Accounts;

namespace NatcraftStudio.Identity.Application.Converters;

public class IdentityConverter : IIdentityConverter
{
    public AccountResponse From(Account account)
    {
        return new AccountResponse
        {
            Id = account.Id.Value,
            FirstName = account.FirstName,
            LastName = account.LastName ?? string.Empty,
            Email = account.Email,
            Initials = account.Initials,
        };
    }
}