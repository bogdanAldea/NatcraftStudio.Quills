using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Domain.Accounts.Repositories;

public interface IAccountRepository
{
    Account CreateAccount(Account account);
    Account UpdateAccount(Account account);
}