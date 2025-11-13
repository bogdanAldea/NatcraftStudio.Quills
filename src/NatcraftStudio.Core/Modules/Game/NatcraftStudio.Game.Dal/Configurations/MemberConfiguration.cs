using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Dal.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        
        builder.HasKey(member => member.Id);

        builder.ConfigureEntityId<Member, MemberId>();

        builder.Property(member => member.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id))
            .IsRequired();
        
        builder.Property(member => member.UserIdentityId)
            .HasConversion(id => id.Value, id => new UserIdentityId(id))
            .IsRequired();

        builder.HasIndex(member => new {member.CampaignId, member.EmailAddress})
            .IsUnique();

        builder.Property(member => member.Role)
            .HasConversion<string>();
    }
}