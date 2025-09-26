using NatcraftStudio.Quills.Domain.Common;

namespace NatcraftStudio.Quills.Domain.Aggregates.Placements;

public class Placement
{
    public AssetId LocatedAssetId { get; set; }

    public LocationId LocationId { get; set; }
}