using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Stories.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.HasKey(story => story.Id);

        builder.ConfigureEntityId<Story, StoryId>();

        builder.Property(story => story.Title)
            .IsRequired();
        
        builder.HasMany(story => story.Elements)
            .WithOne()
            .HasForeignKey(story => story.StoryId);
        
        builder.HasMany(story => story.Edges)
            .WithOne()
            .HasForeignKey(story => story.StoryId); 
    }
}