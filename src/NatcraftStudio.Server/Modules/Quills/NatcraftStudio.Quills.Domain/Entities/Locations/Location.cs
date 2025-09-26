using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Common.Models;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Locations;

public class Location : BaseAsset, IEntity<LocationId>
{
    public LocationId Id { get; init; }
}