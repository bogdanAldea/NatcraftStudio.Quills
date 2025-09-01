using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Application.Converter;

public class QuillsConverter : IQuillsConverter
{
    public IVerbose<int> FromPublicationDomain(IVerbose<PublicationSettingCode> publication)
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
            Title = model.Title,
            Synopsys = model.Synopsys,
            Picture = model.Picture,
            Tags = model.Tags,
            Mode = FromModeDomain(model.Mode),
            Publication = FromPublicationDomain(model.Publication),
        };
    }
}