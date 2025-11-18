using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.System.Domain.__Common.Identifiers;
using NatcraftStudio.System.Domain.Accounts.Entities;
using AccountId = NatcraftStudio.System.Domain.__Common.Identifiers.AccountId;

namespace NatcraftStudio.System.Dal.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ConfigureEntityId<Account, AccountId>();
        
        builder.Property(account => account.UserIdentityId)
            .HasConversion(id => id.Value, value => new UserIdentityId(value))
            .IsRequired();
    }
}