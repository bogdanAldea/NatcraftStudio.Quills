using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;

public class MemberConverter : IMemberConverter
{
    public IntVerbose From(EnumVerbose<MemberRoleCode> role)
    {
        throw new NotImplementedException();
    }

    public EnumVerbose<MemberRoleCode> FromMemberRole(IntVerbose role)
    {
        throw new NotImplementedException();
    }
}