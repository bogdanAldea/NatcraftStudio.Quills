using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Locations;

public class Location : IEntity<LocationId>
{
    public LocationId Id { get; init; }
    
    public AssetId AssetId { get; init; }

    public DocumentableId DocumentableId { get; init; }
}