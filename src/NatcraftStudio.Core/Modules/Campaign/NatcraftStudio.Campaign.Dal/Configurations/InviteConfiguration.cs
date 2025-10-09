using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Campaign.Dal.Configurations;

public class InviteConfiguration : IEntityTypeConfiguration<Invite>
{
    public void Configure(EntityTypeBuilder<Invite> builder)
    {
        builder.ConfigureAggregateId<Invite, InviteId>();
    }
}