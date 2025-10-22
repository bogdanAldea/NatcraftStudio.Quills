using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Definitions;

public class AssetDefinitionConfiguration : IEntityTypeConfiguration<AssetDefinition>
{
    public void Configure(EntityTypeBuilder<AssetDefinition> builder)
    {
        builder.HasKey(assetDefinition => assetDefinition.Id);

        builder.ConfigureEntityId<AssetDefinition, AssetDefinitionId>();
        
        builder.Property(assetDefinition => assetDefinition.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id))
            .IsRequired();
        
        /*builder.HasMany(assetDefinition => assetDefinition.Properties)
            .WithOne()
            .HasForeignKey(assetProperty => assetProperty.AssetTemplateId);*/
    }
}