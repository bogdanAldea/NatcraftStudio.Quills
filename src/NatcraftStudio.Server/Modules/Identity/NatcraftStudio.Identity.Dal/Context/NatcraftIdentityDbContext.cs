using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Identity.Application.Interfaces.Context;
using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.Identity.Domain.Roles;
using NatcraftStudio.Identity.Domain.SystemApps;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.AbstractContexts;

namespace NatcraftStudio.Identity.Dal.Context;

public class NatcraftIdentityDbContext : AbstractDbContext, IIdentityDbContext
{
    public NatcraftIdentityDbContext(DbContextOptions<NatcraftIdentityDbContext> options) 
        : base(options) { }
    
    protected override string Schema => "NatcraftStudio.Identity";
    
    private DbSet<Account> Accounts { get; set; }
    
    private DbSet<Role> Roles { get; set; }
    
    private DbSet<SystemApp> SystemApps { get; set; }
    
    public async Task<Account?> GetAccountByLoginId(string loginId, CancellationToken cancellationToken)
    {
        return await Accounts
            .SingleOrDefaultAsync(account => account.IdentityId == new IdentityId(loginId), cancellationToken);
    }

    public async Task<Account> CreateNewAccount(Account account, CancellationToken cancellationToken)
    {
        var result =  await Accounts.AddAsync(account, cancellationToken);
        await SaveAsync(cancellationToken);
        return result.Entity;
    }
}