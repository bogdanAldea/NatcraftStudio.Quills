using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;

public class InviteConverter : IInviteConverter
{
    public IntVerbose From(EnumVerbose<InviteStatusCode> status)
    {
        return new IntVerbose
        {
            Name = status.Name,
            Value = (int)status.Value
        };
    }

    public IntVerbose From(EnumVerbose<MemberRoleCode> status)
    {
        return new IntVerbose
        {
            Name = status.Name,
            Value = (int)status.Value
        };
    }

    public SentInviteResponse From(Invite invite)
    {
        var member = Member.MemberRoleCodes
            .Single(code => code.Value == invite.MemberRoleCode);
        
        var status = Invite.InviteStatusCodes
            .Single(code => code.Value == invite.StatusCode);

        return new SentInviteResponse
        {
            InviteId = invite.Id.Value,
            CampaignId = invite.CampaignId.Value,
            EmailAddress = invite.InvitedPersonEmail,
            CampaignRole = From(member),
            Status = From(status),
        };
    }
}