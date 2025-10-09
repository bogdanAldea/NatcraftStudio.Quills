using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleConstants;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Campaign.Dal.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Domain.Campaigns.Entities.Campaign>
{
    public void Configure(EntityTypeBuilder<Domain.Campaigns.Entities.Campaign> builder)
    {
        builder.ConfigureAggregateId<Domain.Campaigns.Entities.Campaign, CampaignId>();

        builder.Property(campaign => campaign.Title)
            .HasMaxLength(ValidationRulesConstants.CampaignTitleMaximumLength)
            .IsRequired();
        
        builder.Property(campaign => campaign.Synopsis)
            .HasMaxLength(ValidationRulesConstants.CampaignSynopsysMaximumLength)
            .IsRequired();
        
        builder.Property(campaign => campaign.PictureUrl)
            .IsRequired();
        
        builder.Property(campaign => campaign.Activity)
            .IsRequired();
        
        builder.Property(campaign => campaign.Publication)
            .IsRequired();
        
        builder.Property(campaign => campaign.Mode)
            .IsRequired();
        
        builder
            .HasMany(campaign => campaign.Members)
            .WithOne()
            .HasForeignKey(member => member.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}