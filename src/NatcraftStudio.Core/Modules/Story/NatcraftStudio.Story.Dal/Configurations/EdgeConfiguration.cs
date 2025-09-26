using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Story.Domain.Common;
using NatcraftStudio.Story.Domain.Entities;

namespace NatcraftStudio.Story.Dal.Configurations;

public class EdgeConfiguration : IEntityTypeConfiguration<Edge>
{
    public void Configure(EntityTypeBuilder<Edge> builder)
    {
        builder.HasKey(edge => edge.Id);

        builder.ConfigureEntityId<Edge, EdgeId>();
    }
}