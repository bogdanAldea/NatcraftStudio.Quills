using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NatcraftStudio.Campaign.Domain.Campaigns.Entities;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.DataAccess.Extensions;

namespace NatcraftStudio.Campaign.Dal.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        
        builder.ConfigureEntityId<Member, MemberId>();
        
        builder.Property(character => character.CampaignId)
            .HasConversion(id => id.Value, id => new CampaignId(id));
    }
}