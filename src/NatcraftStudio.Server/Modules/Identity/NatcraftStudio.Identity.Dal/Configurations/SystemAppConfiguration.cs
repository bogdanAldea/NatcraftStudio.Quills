using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Identity.Domain.SystemApps;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Identity.Dal.Configurations;

public class SystemAppConfiguration : IEntityTypeConfiguration<SystemApp>
{
    public void Configure(EntityTypeBuilder<SystemApp> builder)
    {
        builder
            .ConfigureEntityId<SystemApp, SystemAppId>();
    }
}