using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Quills.Dal.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ConfigureEntityId<Campaign, CampaignId>();

        builder
            .OwnsOne(campaign => campaign.Profile, navigation =>
            {
                navigation.ToTable("CampaignProfiles");
                
                navigation.OwnsMany(profile => profile.Tags, tags =>
                {
                    tags.ToTable("CampaignTags");
                });
            })
            .OwnsOne(campaign => campaign.Settings, navigation =>
            {
                navigation.ToTable("CampaignSettings");
            });
        
        builder
            .HasMany(campaign => campaign.Invites)
            .WithOne()
            .HasForeignKey(invite => invite.CampaignId);
    }
}