using NatcraftStudio.Identity.Contracts.Responses;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Application.Interfaces.Converters;

public interface IQuillsConverter
{
    IVerbose<int> FromPublicationDomain(IVerbose<PublicationSettingCode> publication);

    IntVerbose FromModeDomain(IVerbose<CampaignModeCode> mode);
    
    EnumVerbose<PublicationSettingCode> FromPublication(IVerbose<int> publication);
    
    EnumVerbose<CampaignModeCode> FromMode(IVerbose<int> mode);

    CampaignCacheResponse From(CampaignProgressModel model);
}