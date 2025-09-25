using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Entities.Characters;

public class Character : IEntity<CharacterId>
{
    public CharacterId Id { get; init; }

    public AssetId AssetId { get; init; }

    public DocumentableId DocumentableId { get; init; }
}