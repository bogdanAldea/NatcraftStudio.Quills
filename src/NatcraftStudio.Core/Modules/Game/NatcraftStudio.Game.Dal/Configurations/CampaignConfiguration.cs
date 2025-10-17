using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Validations;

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
            .HasMaxLength(CampaignValidationConstants.Synopsys.MaxLength);
        
        builder.Property(campaign => campaign.PictureUrl)
            .IsRequired();
        
        builder.HasMany(calendar => calendar.Members)
            .WithOne()
            .HasForeignKey(member => member.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}