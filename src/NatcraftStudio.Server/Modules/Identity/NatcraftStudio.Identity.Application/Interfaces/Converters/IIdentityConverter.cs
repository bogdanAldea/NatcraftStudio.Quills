using NatcraftStudio.Identity.Application.Contracts.Accounts;
using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;

namespace NatcraftStudio.Identity.Application.Interfaces.Converters;

public interface IIdentityConverter
{
    AccountInternalResponse FromInternal(Account account);
    AccountResponse FromDomain(Account account);
}