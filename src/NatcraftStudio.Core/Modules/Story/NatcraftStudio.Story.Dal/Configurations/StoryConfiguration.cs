using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Story.Domain.Common;

namespace NatcraftStudio.Story.Dal.Configurations;

public class StoryConfiguration : IEntityTypeConfiguration<Domain.Entities.Story>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Story> builder)
    {
        builder.HasKey(story => story.Id);

        builder.ConfigureAggregateId<Domain.Entities.Story, StoryId>();
        
        builder.HasMany(story => story.Elements)
            .WithOne()
            .HasForeignKey(element => element.StoryId);
        
        builder.HasMany(story => story.Edges)
            .WithOne()
            .HasForeignKey(edge => edge.StoryId);

        builder
            .Property(story => story.Title)
            .HasMaxLength(50)
            .IsRequired();
    }
}