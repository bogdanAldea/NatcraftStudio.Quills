using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Application.Converters.Campaigns;

public interface ICampaignConverter
{
    IntVerbose FromPublicationDomain(IVerbose<PublicationCode> publication);

    IntVerbose FromModeDomain(IVerbose<ModeCode> mode);
    
    EnumVerbose<PublicationCode> FromPublication(IVerbose<int> publication);
    
    EnumVerbose<ModeCode> FromMode(IVerbose<int> mode);

    IntVerbose FromStepDomain(IVerbose<CreationStepCode> step);

    CampaignCacheResponse From(CampaignProgressModel model);
}