using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Identity.Domain.Players;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Identity.Dal.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder
            .ConfigureEntityId<Player, PlayerId>();
        
        builder
            .Property(player => player.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id));
        
        builder
            .HasOne(player => player.Account)
            .WithMany(account => account.Players)
            .HasForeignKey(player => player.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(player => player.Role)
            .WithMany()
            .HasForeignKey(player => player.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}