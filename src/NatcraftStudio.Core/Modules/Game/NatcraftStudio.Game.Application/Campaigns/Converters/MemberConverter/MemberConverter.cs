using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;

public class MemberConverter : IMemberConverter
{
    public IntVerbose From(EnumVerbose<MemberRoleCode> role)
    {
        return new IntVerbose
        {
            Name = role.Name,
            Value = (int)role.Value
        };
    }

    public EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose role)
    {
        return new EnumVerbose<MemberRoleCode>
        {
            Name = role.Name,
            Value = (MemberRoleCode)role.Value
        };
    }

    public MemberResponse From(Member member)
    {
        var role = Member.MemberRoleCodes
            .Single(role => role.Value == member.Role);
        
        return new MemberResponse
        {
            MemberId = member.Id.Value,
            UserIdentityId = member.UserIdentityId.Value,
            CampaignId = member.CampaignId.Value,
            MemberRole = From(role)
        };
    }
}