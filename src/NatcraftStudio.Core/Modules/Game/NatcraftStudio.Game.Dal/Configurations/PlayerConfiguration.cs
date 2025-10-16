using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.HasKey(player => player.Id);

        builder.ConfigureEntityId<Player, PlayerId>();
        
        builder.Property(player => player.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id))
            .IsRequired();
        
        builder.Property(player => player.MemberId)
            .HasConversion(id => id.Value, id => new MemberId(id))
            .IsRequired();
        
        builder.Property(player => player.UserIdentityId)
            .HasConversion(id => id.Value, id => new UserIdentityId(id))
            .IsRequired();

        builder
            .HasMany(player => player.Characters)
            .WithOne()
            .HasForeignKey(character => character.PlayerId);
    }
}