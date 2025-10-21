using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Application.__Common.Caching;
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

    public IntVerbose FromStepDomain(IVerbose<CampaignCreationStepCode> step)
    {
        return new IntVerbose
        {
            Name = step.Name,
            Value = (int)step.Value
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

    public CampaignCacheResponse From(CampaignProgressModel model)
    {
        return new CampaignCacheResponse
        {
            SessionId = model.SessionId,
            ValidatingStep = (int)model.ValidatingStep,
            NextStep = (int)model.NextStep,
            CompletedSteps = model.CompletedSteps.Select(x => (int)x).ToList(),   
            RequiredSteps = model.RequiredSteps,
            IsComplete = model.IsComplete,
            Title = model.Title,
            Synopsys = model.Synopsys,
            Picture = model.Picture,
            Tags = model.Tags,
            Mode = model.Mode is not null ? FromModeDomain(model.Mode) : null,
            Publication = model.Publication is not null ? FromPublicationDomain(model.Publication) : null,
            MemberRole = model.MemberRoleCode is not null ? FromMemberRoleDomain(model.MemberRoleCode) : null,
        };
    }

    public CampaignResponse From(Campaign campaign)
    {
        var publication = Campaign.PublicationCodes
            .Single(code => code.Value == campaign.Publication);
        
        var mode = Campaign.ModeCodes
            .Single(code => code.Value == campaign.Mode);

        return new CampaignResponse
        {
            Id = campaign.Id.Value,
            Title = campaign.Title,
            Synopsis = campaign.Synopsis!,
            Publication = FromPublicationDomain(publication),
            Mode = FromModeDomain(mode),
        };
    }
}