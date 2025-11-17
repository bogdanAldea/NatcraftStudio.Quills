using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.System.Application.__Common;
using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Dal.Contexts;

public class SystemDbContext : CoreContext, ISystemDbContext
{
    public SystemDbContext(DbContextOptions<SystemDbContext> options) 
        : base(options) { }

    public SystemDbContext(DbContextOptions<SystemDbContext> options, IOutboxWriter outboxWriter)
        : base(options, outboxWriter)
    {
        Console.WriteLine($"GameDbContext ctx: {base.GetHashCode()}");
    }
    
    protected override string Schema => "SystemDomain";
    public DbSet<Account> Accounts { get; set; }
}