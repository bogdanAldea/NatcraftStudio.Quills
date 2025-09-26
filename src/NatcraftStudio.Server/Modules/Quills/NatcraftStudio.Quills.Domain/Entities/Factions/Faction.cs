using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Common.Models;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Domain.Entities.Factions;

public class Faction : BaseAsset, IEntity<FactionId>
{
    public FactionId Id { get; init; }
}