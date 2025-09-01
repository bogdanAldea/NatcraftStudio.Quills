using NatcraftStudio.Identity.Contracts.Responses;
using NatcraftStudio.Identity.Domain.Accounts;

namespace NatcraftStudio.Identity.Application.Interfaces.Converters;

public interface IIdentityConverter
{
    AccountResponse From(Account account);
}