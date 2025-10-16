using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Stories.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class ElementConfiguration : IEntityTypeConfiguration<Element>
{
    public void Configure(EntityTypeBuilder<Element> builder)
    {
        builder.ToTable("Elements");
        
        builder.HasKey(element => element.Id);

        builder.ConfigureEntityId<Element, ElementId>();
        
        builder.Property(element => element.StoryId)
            .HasConversion(id => id.Value, id => new StoryId(id))
            .IsRequired();

        builder.Property(element => element.Title)
            .IsRequired();

        builder.Property(element => element.Type)
            .IsRequired();

        builder.OwnsMany(element => element.Tags, tag =>
        {
            tag.ToTable("Tags");
        });
    }
}