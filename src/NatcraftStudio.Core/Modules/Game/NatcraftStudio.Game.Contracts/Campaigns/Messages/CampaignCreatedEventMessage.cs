using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Game.Contracts.Campaigns.Messages;

public record CampaignCreatedEventMessage : IEventMessage
{
    public Guid EventId { get; set; }
    public required Guid CampaignId { get; init; }
    public required string CreatorId { get; init; }
    public DateTime OccurredOn { get; init; }
}