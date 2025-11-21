using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;

public interface IInviteConverter
{
    IntVerbose From(EnumVerbose<InviteStatusCode> status);
    
    SentInviteResponse From(Invite invite);
}