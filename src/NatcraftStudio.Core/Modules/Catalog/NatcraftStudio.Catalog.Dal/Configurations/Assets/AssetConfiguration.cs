using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Assets;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.HasKey(asset => asset.Id);

        builder.ConfigureEntityId<Asset, AssetId>();
        
        builder.Property(asset => asset.LibraryId)
            .HasConversion(id => id.Value, id => new LibraryId(id))
            .IsRequired();
        
        builder.Property(asset => asset.AssetDefinitionId)
            .HasConversion(id => id.Value, id => new AssetDefinitionId(id))
            .IsRequired();
        
        builder.Property(asset => asset.AssetTemplateId)
            .HasConversion(id => id.Value, id => new AssetTemplateId(id))
            .IsRequired();
        
        builder.OwnsMany(asset => asset.Tags, config =>
        {
            config.ToTable("AssetTags");
            config.Property(tag => tag.OwnerId).HasConversion(id => id.Value, id => new AssetId { Value = id });
            config.WithOwner().HasForeignKey(tag => tag.OwnerId);
        });
    }
}