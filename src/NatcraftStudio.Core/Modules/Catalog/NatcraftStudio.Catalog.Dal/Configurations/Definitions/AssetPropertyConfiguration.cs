using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Definitions;

public class AssetPropertyConfiguration : IEntityTypeConfiguration<AssetProperty>
{
    public void Configure(EntityTypeBuilder<AssetProperty> builder)
    {
        builder.ToTable("AssetProperty");
           
        builder.HasKey(assetProperty => assetProperty.Id);

        builder.ConfigureEntityId<AssetProperty, AssetPropertyId>();
        
        builder.Property(assetProperty => assetProperty.AssetDefinitionId)
            .HasConversion(id => id.Value, id => new AssetDefinitionId(id))
            .IsRequired();
        
        builder.Property(assetProperty => assetProperty.PropertyDefinitionId)
            .HasConversion(id => id.Value, id => new PropertyDefinitionId(id))
            .IsRequired();
    }
}