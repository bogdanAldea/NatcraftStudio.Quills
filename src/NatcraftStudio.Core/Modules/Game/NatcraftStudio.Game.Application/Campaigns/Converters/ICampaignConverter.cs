using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters;

public interface ICampaignConverter
{
    IntVerbose FromPublicationDomain(IVerbose<PublicationCode> publication);

    IntVerbose FromModeDomain(IVerbose<ModeCode> mode);

    IntVerbose FromMemberRoleDomain(IVerbose<MemberRoleCode> mode);
    
    IntVerbose FromStepDomain(IVerbose<CampaignCreationStepCode> step);
    
    EnumVerbose<PublicationCode> FromPublication(IVerbose<int> publication);
    
    EnumVerbose<MemberRoleCode> FromMemberRole(IVerbose<int> memberRole);
    
    EnumVerbose<ActivityCode> FromActivity(IVerbose<int> activity);
    
    EnumVerbose<ModeCode> FromMode(IVerbose<int> mode);

    CampaignCacheResponse From(CampaignProgressModel model);

    CampaignResponse From(Campaign campaign);
}