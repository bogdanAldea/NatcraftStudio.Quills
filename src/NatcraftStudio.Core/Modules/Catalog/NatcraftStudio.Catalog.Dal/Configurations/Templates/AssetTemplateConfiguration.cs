using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Templates.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Templates;

public class AssetTemplateConfiguration : IEntityTypeConfiguration<AssetTemplate>
{
    public void Configure(EntityTypeBuilder<AssetTemplate> builder)
    {
        builder.HasKey(template => template.Id);

        builder.ConfigureEntityId<AssetTemplate, AssetTemplateId>();
        
        builder.Property(template => template.AssetDefinitionId)
            .HasConversion(id => id.Value, id => new AssetDefinitionId(id))
            .IsRequired();

        builder.OwnsOne(template => template.Source, config =>
        {
            config.ToTable("TemplateSources");
            config.WithOwner().HasForeignKey(source => source.TemplateId);
        });
    }
}