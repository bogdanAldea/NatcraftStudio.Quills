using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Common.Models;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Enums;

namespace NatcraftStudio.Quills.Domain.Entities.Characters;

public class Character : BaseAsset, IEntity<CharacterId>
{
    private readonly List<BaseTag> _aliases = new List<BaseTag>();
    
    public CharacterId Id { get; init; }

    public bool IsAlive { get; private set; }

    public int AgeInYears { get; private set; }

    public string PictureUrl { get; private set; } = null!;

    public IReadOnlyCollection<BaseTag> Aliases => _aliases;
}