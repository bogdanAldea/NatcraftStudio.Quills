using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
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

    public static Member CreateAsync(MemberBuildModel model)
    {
        var member = new Member
        {
            Id = new MemberId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            UserIdentityId = model.UserIdentityId,
            Role = model.MemberRoleCode,
            EmailAddress = model.EmailAddress,
        };
        
        return member;
    }
}