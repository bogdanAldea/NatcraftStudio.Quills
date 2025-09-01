using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Identity.Domain.Accounts;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Identity.Dal.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder
            .ConfigureEntityId<Account, AccountId>();

        builder
            .Property(account => account.IdentityId)
            .HasConversion(id => id.Value, value => new IdentityId(value));
        
        builder
            .HasKey(account => account.Id);
        
        builder
            .HasMany(account => account.Players)
            .WithOne(player => player.Account)
            .HasForeignKey(player => player.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}