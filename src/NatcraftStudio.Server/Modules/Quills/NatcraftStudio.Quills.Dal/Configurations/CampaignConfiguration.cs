using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Quills.Dal.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ConfigureEntityId<Campaign, CampaignId>();
    }
}