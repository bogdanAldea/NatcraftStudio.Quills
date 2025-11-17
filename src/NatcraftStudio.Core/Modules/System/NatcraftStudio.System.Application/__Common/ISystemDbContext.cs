using Microsoft.EntityFrameworkCore;
using NatcraftStudio.System.Domain.Accounts.Entities;

namespace NatcraftStudio.System.Application.__Common;

public interface ISystemDbContext
{
    public DbSet<Account> Accounts { get; set; }
}