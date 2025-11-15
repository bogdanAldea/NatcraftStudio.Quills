using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.CampaignConverter;

public interface ICampaignConverter
{
    IntVerbose From(EnumVerbose<PublicationCode> publication);

    IntVerbose From(EnumVerbose<ModeCode> mode);

    /*IntVerbose From(EnumVerbose<MemberRoleCode> mode);*/
    
    IntVerbose From(EnumVerbose<ActivityCode> activity);
    
    /*IntVerbose From(EnumVerbose<InviteStatusCode> status);*/
    
    EnumVerbose<PublicationCode> FromPublication(IntVerbose publication);
    
    /*EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose memberRole);*/
    
    EnumVerbose<ActivityCode> FromActivity(IntVerbose activity);
    
    EnumVerbose<ModeCode> FromMode(IntVerbose mode);

    CampaignResponse From(Campaign campaign, string location);
}