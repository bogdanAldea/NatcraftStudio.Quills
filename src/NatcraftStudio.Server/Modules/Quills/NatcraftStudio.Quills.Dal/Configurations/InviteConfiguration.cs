using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Quills.Domain.Aggregates.Invites;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Quills.Dal.Configurations;

public class InviteConfiguration : IEntityTypeConfiguration<Invite>
{
    public void Configure(EntityTypeBuilder<Invite> builder)
    {
        builder.ConfigureEntityId<Invite, InviteId>();
        
        builder
            .Property(invite => invite.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id));   
    }
}