using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Players.Responses;

namespace NatcraftStudio.Game.Contracts.Players.Services;

public interface IPlayerReadService
{
    Task<Result<IReadOnlyCollection<PlayerResponse>>> GetPlayerProfilesForUserAsync(
        CancellationToken cancellationToken);
}