using NatcraftStudio.Quills.Domain.Aggregates.LIbraries;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Maps;

public class Map : AggregateRoot<MapId>
{
    private readonly List<Pin> _pins = new();

    public CampaignId CampaignId { get; set; }

    public LocationId LocationId { get; set; }
    
    public IReadOnlyCollection<Pin> Pins => _pins;
}