using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Libraries;

public class FolderConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("Folders");
        
        builder.HasKey(folder => folder.Id);

        builder.ConfigureEntityId<Folder, FolderId>();
        
        builder.Property(folder => folder.LibraryId)
            .HasConversion(id => id.Value, id => new LibraryId(id))
            .IsRequired();
        
        builder.HasMany(folder => folder.FolderItems)
            .WithOne()
            .HasForeignKey(folder => folder.FolderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsMany(folder => folder.FolderPermissions, config =>
        {
            config.ToTable("FolderPermissions");
            
            config.Property(folder => folder.FolderId)
                .HasConversion(id => id.Value, id => new FolderId(id))
                .IsRequired();
            
            config.Property(folder => folder.MemberId)
                .HasConversion(id => id.Value, id => new MemberId(id))
                .IsRequired();
        });

    }
}