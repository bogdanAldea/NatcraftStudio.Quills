using NatcraftStudio.System.Application.__Common;
using NatcraftStudio.System.Domain.Accounts.Entities;
using NatcraftStudio.System.Domain.Accounts.Repositories;

namespace NatcraftStudio.System.Dal.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ISystemDbContext _context;

    public AccountRepository(ISystemDbContext context)
    {
        _context = context;
    }

    public Account CreateAccount(Account account)
    {
        var created = _context.Accounts.Add(account);
        return created.Entity;
    }

    public Account UpdateAccount(Account account)
    {
        var updated = _context.Accounts.Update(account);
        return updated.Entity;
    }
}