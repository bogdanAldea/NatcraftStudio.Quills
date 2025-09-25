using NatcraftStudio.Identity.Application.Contracts.Accounts;
using NatcraftStudio.Identity.Application.Interfaces.Converters;
using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;

namespace NatcraftStudio.Identity.Application.Converters;

public class IdentityConverter : IIdentityConverter
{
    public AccountInternalResponse FromInternal(Account account)
    {
        return new AccountInternalResponse
        {
            Id = account.Id.Value,
            FirstName = account.FirstName,
            LastName = account.LastName ?? string.Empty,
            Email = account.Email,
            Initials = account.Initials,
        };
    }

    public AccountResponse FromDomain(Account account)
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