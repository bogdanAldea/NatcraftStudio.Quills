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

    public static Member CreateGameMasterMember(
        CampaignId campaignId, 
        string emailAddress)
    {
        return CreateAsync(campaignId, MemberRoleCode.GameMaster, emailAddress);
    }

    public static Member CreatePlayerMember(
        CampaignId campaignId,
        string emailAddress)
    {
        return CreateAsync(campaignId, MemberRoleCode.Player, emailAddress);
    }

    private static Member CreateAsync(
        CampaignId campaignId, 
        MemberRoleCode memberRoleCode,
        string emailAddress)
    {
        var member = new Member
        {
            Id = new MemberId(Guid.NewGuid()),
            CampaignId = campaignId,
            Role = memberRoleCode,
            EmailAddress = emailAddress,
        };
        
        return member;
    }
}