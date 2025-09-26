using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.MapPins;

public record MapPin
{
    public MapId MapId { get; init; }

    public AssetId AssetId { get; init; }

    public double XPosition { get; init; }

    public double YPosition { get; init; }
}