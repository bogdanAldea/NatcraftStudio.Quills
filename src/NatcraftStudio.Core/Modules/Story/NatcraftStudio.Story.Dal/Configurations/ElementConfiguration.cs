using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Story.Domain.Common;
using NatcraftStudio.Story.Domain.Entities;

namespace NatcraftStudio.Story.Dal.Configurations;

public class ElementConfiguration : IEntityTypeConfiguration<Element>
{
    public void Configure(EntityTypeBuilder<Element> builder)
    {
        builder.HasKey(element => element.Id);

        builder.ConfigureEntityId<Element, ElementId>();

        builder.OwnsMany(element => element.Tags, owned =>
        {
            owned.ToTable("ElementTags");
            owned.Property(tag => tag.Value).IsRequired();
        });
    }
}