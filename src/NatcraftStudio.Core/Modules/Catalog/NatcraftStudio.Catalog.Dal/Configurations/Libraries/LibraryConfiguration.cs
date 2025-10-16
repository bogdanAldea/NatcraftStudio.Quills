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

        builder.HasMany(library => library.Folders)
            .WithOne()
            .HasForeignKey(folder => folder.LibraryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}