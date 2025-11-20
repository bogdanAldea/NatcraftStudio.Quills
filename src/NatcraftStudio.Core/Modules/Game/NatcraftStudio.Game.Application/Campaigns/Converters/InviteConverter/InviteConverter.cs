using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;

public class InviteConverter : IInviteConverter
{
    public IntVerbose From(EnumVerbose<InviteStatusCode> status)
    {
        return new IntVerbose
        {
            Name = status.Name,
            Value = (int)status.Value
        };
    }
}