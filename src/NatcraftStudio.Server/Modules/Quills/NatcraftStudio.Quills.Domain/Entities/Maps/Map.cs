using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.MapPins;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Maps;

public class Map : AggregateRoot<MapId>
{
    private readonly List<MapPin> _pins = new List<MapPin>();

    public string PictureUrl { get; private set; } = null!;

    public IReadOnlyCollection<MapPin> Pins => _pins;
}