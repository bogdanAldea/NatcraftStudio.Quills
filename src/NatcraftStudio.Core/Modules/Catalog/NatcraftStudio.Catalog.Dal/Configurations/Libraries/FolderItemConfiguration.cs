using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Libraries;

public class FolderItemConfiguration : IEntityTypeConfiguration<FolderItem>
{
    public void Configure(EntityTypeBuilder<FolderItem> builder)
    {
        builder.ToTable("FolderItems");
        
        builder.HasKey(folderItem => folderItem.Id);

        builder.ConfigureEntityId<FolderItem, FolderItemId>();
        
        builder.Property(folderItem => folderItem.FolderId)
            .HasConversion(id => id.Value, id => new FolderId(id))
            .IsRequired();
    }
}