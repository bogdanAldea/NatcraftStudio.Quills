using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;

public interface IInviteConverter
{
    IntVerbose From(EnumVerbose<InviteStatusCode> status);
}