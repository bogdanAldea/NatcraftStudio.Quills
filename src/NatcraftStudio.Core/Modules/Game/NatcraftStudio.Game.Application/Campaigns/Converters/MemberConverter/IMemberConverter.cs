using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;

public interface IMemberConverter
{
    IntVerbose From(EnumVerbose<MemberRoleCode> role);
    
    EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose role);

    MemberResponse From(Member member);
}