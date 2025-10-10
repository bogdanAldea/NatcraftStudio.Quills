using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Players.CreateCharacterForPlayer;

public record CreateCharacterForPlayerCommand : IBaseCommand<Guid>
{
    public required string UserIdentity { get; init; }
    public required CharacterId CharacterId { get; init; }
}