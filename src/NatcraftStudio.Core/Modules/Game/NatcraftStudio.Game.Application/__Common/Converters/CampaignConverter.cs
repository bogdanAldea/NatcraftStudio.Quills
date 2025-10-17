using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.__Common.Converters;

public class CampaignConverter : ICampaignConverter
{
    public IVerbose<int> FromPublicationDomain(IVerbose<PublicationCode> publication)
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
        };
    }
}