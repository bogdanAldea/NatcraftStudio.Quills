using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Entities.Characters;
using NatcraftStudio.Quills.Domain.Entities.Factions;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Affiliations;

public class Affiliation : IEntity<AffiliationId>
{
    public AffiliationId Id { get; init; }
    
    public Character Character { get; init; } = null!;
    
    public Faction Faction { get; init; } = null!;

    public bool IsCharacterMemberStill { get; private set; }
}