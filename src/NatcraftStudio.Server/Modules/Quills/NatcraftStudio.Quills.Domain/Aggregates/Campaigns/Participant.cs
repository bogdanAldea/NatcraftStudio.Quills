using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Campaigns;

public class Participant : IEntity<ParticipantId>
{
    public ParticipantId Id { get; init; }
    public CampaignId CampaignId { get; set; }
}