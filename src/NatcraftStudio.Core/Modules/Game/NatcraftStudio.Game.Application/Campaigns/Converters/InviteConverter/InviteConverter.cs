using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;

public class InviteConverter : IInviteConverter
{
    public IntVerbose From(EnumVerbose<InviteStatusCode> status)
    {
        throw new NotImplementedException();
    }
}