using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Domain.Campaigns.Entities;

public class Member : IEntity<MemberId>
{
    public static EnumVerbose<MemberRoleCode>[] MemberRoleCodes =>
    [
        new EnumVerbose<MemberRoleCode>() { Name = "Game Master", Value = MemberRoleCode.GameMaster },
        new EnumVerbose<MemberRoleCode>() { Name = "Co Game Master", Value = MemberRoleCode.CoGameMaster },
        new EnumVerbose<MemberRoleCode>() { Name = "Player", Value = MemberRoleCode.Player },
    ];
    
    public MemberId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public UserIdentityId UserIdentityId { get; init; }

    public MemberRoleCode Role { get; private set; }

    public string EmailAddress { get; private set; } = null!;

    public static Member CreateGameMasterMember(
        CampaignId campaignId, 
        UserIdentityId userIdentityId,
        MemberRoleCode memberRoleCode,
        string emailAddress)
    {
        return CreateAsync(campaignId, userIdentityId, memberRoleCode, emailAddress);
    }

    public static Member CreatePlayerMember(
        CampaignId campaignId,
        UserIdentityId userIdentityId,
        string emailAddress)
    {
        return CreateAsync(campaignId, userIdentityId, MemberRoleCode.Player, emailAddress);
    }

    private static Member CreateAsync(
        CampaignId campaignId, 
        UserIdentityId userIdentityId,
        MemberRoleCode memberRoleCode,
        string emailAddress)
    {
        var member = new Member
        {
            Id = new MemberId(Guid.NewGuid()),
            CampaignId = campaignId,
            UserIdentityId = userIdentityId,
            Role = memberRoleCode,
            EmailAddress = emailAddress,
        };
        
        return member;
    }
}