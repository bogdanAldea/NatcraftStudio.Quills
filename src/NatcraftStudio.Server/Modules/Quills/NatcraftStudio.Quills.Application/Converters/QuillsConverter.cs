using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Application.Converters;

public class QuillsConverter : IQuillsConverter
{
    public IntVerbose FromPublicationDomain(IVerbose<PublicationSettingCode> publication)
    {
        return new IntVerbose
        {
            Name = publication.Name,
            Value = (int)publication.Value
        };
    }

    public IntVerbose FromModeDomain(IVerbose<CampaignModeCode> mode)
    {
        return new IntVerbose
        {
            Name = mode.Name,
            Value = (int)mode.Value
        };
    }

    public IntVerbose FromStepDomain(IVerbose<CampaignStepCode> step)
    {
        return new IntVerbose
        {
            Name = step.Name,
            Value = (int)step.Value
        };
    }

    public EnumVerbose<PublicationSettingCode> FromPublication(IVerbose<int> publication)
    {
        return new EnumVerbose<PublicationSettingCode>
        {
            Name = publication.Name,
            Value = (PublicationSettingCode)publication.Value
        };
    }

    public EnumVerbose<CampaignModeCode> FromMode(IVerbose<int> mode)
    {
        return new EnumVerbose<CampaignModeCode>
        {
            Name = mode.Name,
            Value = (CampaignModeCode)mode.Value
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