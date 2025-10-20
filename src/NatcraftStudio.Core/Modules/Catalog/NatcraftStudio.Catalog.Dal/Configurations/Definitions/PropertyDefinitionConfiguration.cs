using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using PropertyDefinition = NatcraftStudio.Catalog.Domain.Definitions.Entities.PropertyDefinition;

namespace NatcraftStudio.Catalog.Dal.Configurations.Definitions;

public class PropertyDefinitionConfiguration : IEntityTypeConfiguration<PropertyDefinition>
{
    public void Configure(EntityTypeBuilder<PropertyDefinition> builder)
    {
        builder.HasKey(propertyDefinition => propertyDefinition.Id);

        builder.ConfigureEntityId<PropertyDefinition, PropertyDefinitionId>();
        
        builder.Property(propertyDefinition => propertyDefinition.AssetDefinitionId)
            .HasConversion(id => id.Value, id => new AssetDefinitionId(id))
            .IsRequired();
    }
}