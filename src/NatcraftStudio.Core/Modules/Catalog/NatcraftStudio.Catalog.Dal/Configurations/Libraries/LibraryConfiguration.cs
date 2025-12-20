using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Catalog.Dal.Configurations.Libraries;

public class LibraryConfiguration : IEntityTypeConfiguration<Library>
{
    public void Configure(EntityTypeBuilder<Library> builder)
    {
        builder.HasKey(library => library.Id);

        builder.ConfigureEntityId<Library, LibraryId>();
        
        builder.Property(library => library.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id))
            .IsRequired();
        
        builder.Property(library => library.CreatedByUser)
            .HasConversion(id => id.Value, id => new UserIdentityId(id))
            .IsRequired();

        builder.OwnsMany(library => library.Permissions, config =>
        {
            config.ToTable("LibraryPermissions");
            config.WithOwner().HasForeignKey("LibraryId");
            config.Property(permission => permission.LibraryId)
                .HasConversion(id => id.Value, id => new LibraryId(id));
            config.Property(permission => permission.MemberId)
                .HasConversion(id => id.Value, id => new MemberId(id));
        });

        builder.OwnsMany(library => library.AllowedAssets, config =>
        {
            config.ToTable("LibraryCategories");
            config.WithOwner().HasForeignKey(category => category.LibraryId);
            config.Property(category => category.LibraryId)
                .HasConversion(id => id.Value, id => new LibraryId(id));
        });
    }
}