using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.CampaignConverter;

public class CampaignConverter : ICampaignConverter
{
    public IntVerbose From(EnumVerbose<PublicationCode> publication)
    {
        return new IntVerbose
        {
            Name = publication.Name,
            Value = (int)publication.Value
        };
    }

    public IntVerbose From(EnumVerbose<ModeCode> mode)
    {
        return new IntVerbose
        {
            Name = mode.Name,
            Value = (int)mode.Value
        };
    }
    
    public IntVerbose From(EnumVerbose<MemberRoleCode> mode)
    {
        return new IntVerbose
        {
            Name = mode.Name,
            Value = (int)mode.Value
        };
    }

    public IntVerbose From(EnumVerbose<ActivityCode> activity)
    {
        return new IntVerbose
        {
            Name = activity.Name,
            Value = (int)activity.Value
        };
    }

    public IntVerbose From(EnumVerbose<CampaignCreationStepCode> step)
    {
        return new IntVerbose
        {
            Name = step.Name,
            Value = (int)step.Value
        };
    }

    public IntVerbose From(EnumVerbose<InviteStatusCode> status)
    {
        return new IntVerbose
        {
            Name = status.Name,
            Value = (int)status.Value
        };
    }

    public EnumVerbose<PublicationCode> FromPublication(IntVerbose publication)
    {
        return new EnumVerbose<PublicationCode>
        {
            Name = publication.Name,
            Value = (PublicationCode)publication.Value
        };
    }

    public EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose memberRole)
    {
        return new EnumVerbose<MemberRoleCode>
        {
            Name = memberRole.Name,
            Value = (MemberRoleCode)memberRole.Value
        };
    }

    public EnumVerbose<ActivityCode> FromActivity(IntVerbose activity)
    {
        return new EnumVerbose<ActivityCode>
        {
            Name = activity.Name,
            Value = (ActivityCode)activity.Value
        };
    }

    public EnumVerbose<ModeCode> FromMode(IntVerbose mode)
    {
        return new EnumVerbose<ModeCode>
        {
            Name = mode.Name,
            Value = (ModeCode)mode.Value
        };
    }

    public CampaignResponse From(Campaign campaign, string location)
    {
        var publication = Campaign.PublicationCodes
            .Single(code => code.Value == campaign.Publication);
        
        var mode = Campaign.ModeCodes
            .Single(code => code.Value == campaign.Mode);
        
        var activity = Campaign.ActivityCodes
            .Single(code => code.Value == campaign.Activity);

        return new CampaignResponse
        {
            Id = campaign.Id.Value,
            Title = campaign.Title,
            Synopsis = campaign.Synopsis!,
            Tags = string.Join(" | ", campaign.Tags.Select(t => t.Value)),
            PictureUrl = $"{location}{campaign.PictureUrl}",
            Publication = From(publication),
            Mode = From(mode),
            Activity = From(activity),
            Members = campaign.Members.Select(member => new MemberResponse
                {
                    MemberId = member.Id.Value,
                    CampaignId = member.CampaignId.Value,
                    MemberRole = From(Member.MemberRoleCodes.Single(role => role.Value == member.Role)),
                    UserIdentityId = member.UserIdentityId.Value,
                })
                .ToList()
        };
    }
}