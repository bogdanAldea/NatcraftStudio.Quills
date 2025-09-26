using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Player.Domain.Common;

namespace NatcraftStudio.Player.Domain.Entities;

public class Character : IEntity<CharacterId>
{
    public CharacterId Id { get; init; }

    public PlayerId PlayerId { get; init; }

    public bool IsActive { get; private set; }
}