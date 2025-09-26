using NatcraftStudio.Campaign.Domain.Enums;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Validators;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Domain.Entities;

public class Member : IEntity<MemberId>
{
    public static EnumVerbose<MemberRoleCode>[] MemberRoleCodes =>
    [
        new EnumVerbose<MemberRoleCode>() { Name = "Game Master", Value = MemberRoleCode.GameMaster },
        new EnumVerbose<MemberRoleCode>() { Name = "Player", Value = MemberRoleCode.Player },
    ];
    
    public MemberId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public MemberRoleCode Role { get; set; }

    public static async Task<Member> CreateAsync(CampaignId campaignId, MemberRoleCode memberRoleCode,
        CancellationToken cancellationToken)
    {
        var member = new Member
        {
            Id = new MemberId(Guid.NewGuid()),
            CampaignId = campaignId,
            Role = memberRoleCode,
        };
        
        await new MemberValidator()
            .ValidateDomainModelAsync(member, cancellationToken);
        
        return member;
    }
}