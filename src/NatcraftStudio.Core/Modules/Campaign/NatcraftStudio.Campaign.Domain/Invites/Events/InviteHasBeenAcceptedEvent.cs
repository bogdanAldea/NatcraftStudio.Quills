using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Campaign.Domain.Invites.Events;

public record InviteHasBeenAcceptedEvent : IDomainEvent
{
    public required Guid EventId { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.Now;

    public required CampaignId CampaignId { get; init; }

    public required string InvitedPersonEmail { get; init; }
}