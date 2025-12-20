using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Campaigns.Validations;
using NatcraftStudio.Game.Domain.Campaigns.Validations.Campaigns;

namespace NatcraftStudio.Game.Dal.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.HasKey(campaign => campaign.Id);

        builder.ConfigureEntityId<Campaign, CampaignId>();

        builder.Property(campaign => campaign.Title)
            .HasMaxLength(CampaignValidationConstants.Title.MaxLength)
            .IsRequired();

        builder.Property(campaign => campaign.Synopsis)
            .HasMaxLength(CampaignValidationConstants.Synopsis.MaxLength);
        
        builder.Property(campaign => campaign.PictureUrl)
            .IsRequired();

        builder.Property(campaign => campaign.Activity)
            .HasConversion<string>();
        
        builder.Property(campaign => campaign.Publication)
            .HasConversion<string>();
        
        builder.Property(campaign => campaign.Mode)
            .HasConversion<string>();
        
        builder.HasMany(campaign => campaign.Members)
            .WithOne()
            .HasForeignKey(member => member.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsMany(campaign => campaign.Tags, config =>
        {
            config.ToTable("CampaignTags");
            config.Property(tag => tag.OwnerId).HasConversion(id => id.Value, id => new CampaignId { Value = id });
            config.WithOwner().HasForeignKey(x => x.OwnerId);
        });
    }
}