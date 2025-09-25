using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Factions;

public class Faction : IEntity<FactionId>
{
    public FactionId Id { get; init; }
    
    public AssetId AssetId { get; init; }

    public DocumentableId DocumentableId { get; init; }
}