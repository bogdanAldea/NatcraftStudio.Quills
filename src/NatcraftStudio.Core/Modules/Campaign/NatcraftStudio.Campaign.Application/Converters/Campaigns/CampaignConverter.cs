using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Application.Converters.Campaigns;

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
    
    public IntVerbose FromStepDomain(IVerbose<CreationStepCode> step)
    {
        return new IntVerbose
        {
            Name = step.Name,
            Value = (int)step.Value
        };
    }

    public CampaignCacheResponse From(CampaignProgressModel model)
    {
        return new CampaignCacheResponse
        {
            SessionId = model.SessionId,
            Title = model.Title,
            Synopsys = model.Synopsys,
            Picture = model.Picture is not null ? $"{model.Picture.Location}/{model.Picture.Path}" : string.Empty,
            Tags = model.Tags ?? [],
            Mode = model.Mode != null ? FromModeDomain(model.Mode) : null,
            Publication = model.Publication != null ? FromPublicationDomain(model.Publication) : null,
            CompletedSteps = model.CompletedSteps.Select(FromStepDomain).ToList(),
            RequiredSteps = model.RequiredSteps.Select(FromStepDomain).ToList(),
        };
    }
}