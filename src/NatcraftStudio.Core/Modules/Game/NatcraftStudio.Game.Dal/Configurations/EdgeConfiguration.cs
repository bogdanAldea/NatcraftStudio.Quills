using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Stories.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class EdgeConfiguration : IEntityTypeConfiguration<Edge>
{
    public void Configure(EntityTypeBuilder<Edge> builder)
    {
        builder.ToTable("Edges");
        
        builder.HasKey(edge => edge.Id);

        builder.ConfigureEntityId<Edge, EdgeId>();
        
        builder.Property(edge => edge.StoryId)
            .HasConversion(id => id.Value, id => new StoryId(id))
            .IsRequired();
        
        builder.Property(edge => edge.ToElementId)
            .HasConversion(id => id.Value, id => new ElementId(id))
            .IsRequired();
        
        builder.Property(edge => edge.FromElementId)
            .HasConversion(id => id.Value, id => new ElementId(id))
            .IsRequired();

        builder.Property(edge => edge.EdgeCode)
            .HasConversion<string>();
    }
}