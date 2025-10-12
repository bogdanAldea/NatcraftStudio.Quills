using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Map.Domain.Common;

namespace NatcraftStudio.Map.Domain.Entities;

public class Map : AggregateRoot, IEntity<MapId>
{
    private readonly List<Pin> _pins = new();

    public MapId Id { get; init; }
    
    public LocationId LocationId { get; init; }

    public string PictureUrl { get; private set; } = null!;

    public IReadOnlyCollection<Pin> Pins => _pins;
}