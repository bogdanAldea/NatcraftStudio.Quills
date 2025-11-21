using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Application.Campaigns.Converters.CampaignConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;

public class CampaignAggregateConverter : ICampaignAggregateConverter
{
    private readonly ICampaignConverter _campaignConverter;
    private readonly IInviteConverter _inviteConverter;
    private readonly IMemberConverter _memberConverter;

    public CampaignAggregateConverter(
        ICampaignConverter campaignConverter, 
        IInviteConverter inviteConverter, 
        IMemberConverter memberConverter)
    {
        _campaignConverter = campaignConverter;
        _inviteConverter = inviteConverter;
        _memberConverter = memberConverter;
    }

    public IntVerbose From(EnumVerbose<PublicationCode> publication)
        => _campaignConverter.From(publication);

    public IntVerbose From(EnumVerbose<ModeCode> mode)
        => _campaignConverter.From(mode);

    public IntVerbose From(EnumVerbose<ActivityCode> activity)
        => _campaignConverter.From(activity);

    public EnumVerbose<PublicationCode> FromPublication(IntVerbose publication)
        => _campaignConverter.FromPublication(publication);

    public EnumVerbose<ActivityCode> FromActivity(IntVerbose activity)
        => _campaignConverter.FromActivity(activity);

    public EnumVerbose<ModeCode> FromMode(IntVerbose mode)
        => _campaignConverter.FromMode(mode);

    public CampaignResponse From(Campaign campaign, string location)
        => _campaignConverter.From(campaign, location);

    public IntVerbose From(EnumVerbose<InviteStatusCode> status)
        => _inviteConverter.From(status);

    public IntVerbose From(EnumVerbose<MemberRoleCode> role)
        => _memberConverter.From(role);

    public SentInviteResponse From(Invite invite)
        => _inviteConverter.From(invite);

    public EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose role)
        => _memberConverter.FromMemberRole(role);
}