using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters;

public class CampaignConverter : ICampaignConverter
{
    public IntVerbose FromPublicationDomain(IVerbose<PublicationCode> publication)
    {
        return new IntVerbose
        {
            Name = publication.Name,
            Value = (int)publication.Value
        };
    }

    public IntVerbose FromModeDomain(IVerbose<ModeCode> mode)
    {
        return new IntVerbose
        {
            Name = mode.Name,
            Value = (int)mode.Value
        };
    }
    
    public IntVerbose FromMemberRoleDomain(IVerbose<MemberRoleCode> mode)
    {
        return new IntVerbose
        {
            Name = mode.Name,
            Value = (int)mode.Value
        };
    }

    public IntVerbose FromActivityDomain(IVerbose<ActivityCode> activity)
    {
        return new IntVerbose
        {
            Name = activity.Name,
            Value = (int)activity.Value
        };
    }

    public IntVerbose FromStepDomain(IVerbose<CampaignCreationStepCode> step)
    {
        return new IntVerbose
        {
            Name = step.Name,
            Value = (int)step.Value
        };
    }

    public IntVerbose FromInviteStatusDomain(IVerbose<InviteStatusCode> status)
    {
        return new IntVerbose
        {
            Name = status.Name,
            Value = (int)status.Value
        };
    }

    public EnumVerbose<PublicationCode> FromPublication(IVerbose<int> publication)
    {
        return new EnumVerbose<PublicationCode>
        {
            Name = publication.Name,
            Value = (PublicationCode)publication.Value
        };
    }

    public EnumVerbose<MemberRoleCode> FromMemberRole(IVerbose<int> memberRole)
    {
        return new EnumVerbose<MemberRoleCode>
        {
            Name = memberRole.Name,
            Value = (MemberRoleCode)memberRole.Value
        };
    }

    public EnumVerbose<ActivityCode> FromActivity(IVerbose<int> activity)
    {
        return new EnumVerbose<ActivityCode>
        {
            Name = activity.Name,
            Value = (ActivityCode)activity.Value
        };
    }

    public EnumVerbose<ModeCode> FromMode(IVerbose<int> mode)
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
            Publication = FromPublicationDomain(publication),
            Mode = FromModeDomain(mode),
            Activity = FromActivityDomain(activity),
            Players = campaign.Members.Select(member => member.Id.Value.ToString()).ToList()
        };
    }
}