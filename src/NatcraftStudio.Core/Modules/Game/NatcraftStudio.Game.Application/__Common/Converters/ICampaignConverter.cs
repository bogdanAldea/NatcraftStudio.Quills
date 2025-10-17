using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.__Common.Converters;

public interface ICampaignConverter
{
    IVerbose<int> FromPublicationDomain(IVerbose<PublicationCode> publication);

    IntVerbose FromModeDomain(IVerbose<ModeCode> mode);
    
    IntVerbose FromStepDomain(IVerbose<CampaignCreationStepCode> step);
    
    EnumVerbose<PublicationCode> FromPublication(IVerbose<int> publication);
    
    EnumVerbose<ModeCode> FromMode(IVerbose<int> mode);

    CampaignCacheResponse From(CampaignProgressModel model);
}