using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Application.Accounts.Converters;

public interface IAccountConverter
{
    AccountResponse From(Account account);
}