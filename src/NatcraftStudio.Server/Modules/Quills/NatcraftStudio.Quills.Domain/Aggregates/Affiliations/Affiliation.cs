using NatcraftStudio.Quills.Domain.Common;

namespace NatcraftStudio.Quills.Domain.Aggregates.Affiliations;

public class Affiliation
{
    public CharacterId CharacterId { get; set; }

    public FactionId FactionId { get; set; }
}