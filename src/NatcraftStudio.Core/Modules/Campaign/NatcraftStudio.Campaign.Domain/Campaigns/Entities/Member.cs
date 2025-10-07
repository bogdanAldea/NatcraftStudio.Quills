using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Domain.Campaigns.Entities;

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

    public string EmailAddress { get; set; } = null!;

    public static async Task<Member> CreateGameMasterMember(
        CampaignId campaignId, 
        string emailAddress,
        CancellationToken cancellationToken)
    {
        return await CreateAsync(campaignId, MemberRoleCode.GameMaster, emailAddress, cancellationToken);
    }

    public static async Task<Member> CreatePlayerMember(
        CampaignId campaignId,
        string emailAddress,
        CancellationToken cancellationToken)
    {
        return await CreateAsync(campaignId, MemberRoleCode.Player, emailAddress, cancellationToken);
    }

    private static async Task<Member> CreateAsync(
        CampaignId campaignId, 
        MemberRoleCode memberRoleCode,
        string emailAddress,
        CancellationToken cancellationToken)
    {
        var member = new Member
        {
            Id = new MemberId(Guid.NewGuid()),
            CampaignId = campaignId,
            Role = memberRoleCode,
            EmailAddress = emailAddress,
        };
        
        await new MemberValidator()
            .ValidateDomainModelAsync(member, cancellationToken);
        
        return member;
    }
}