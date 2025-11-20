using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class InviteConfiguration : IEntityTypeConfiguration<Invite>
{
    public void Configure(EntityTypeBuilder<Invite> builder)
    {
        builder.HasKey(invite => invite.Id);
        
        builder.ConfigureEntityId<Invite, InviteId>();
        
        builder.Property(invite => invite.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id))
            .IsRequired();

        builder.HasIndex(invite => new {invite.Id, invite.CampaignId, invite.InvitedPersonEmail})
            .IsUnique();

        builder.Property(invite => invite.StatusCode)
            .HasConversion<string>();
    }
}