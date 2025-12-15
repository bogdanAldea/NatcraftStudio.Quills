using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Players.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Players.Services.ReadService;

public partial class PlayerReadService
{
    public async Task<Result<IReadOnlyCollection<PlayerResponse>>> GetPlayerProfilesForUserAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var players = await _dbContext.Players
                .AsNoTracking()
                .Include(player => player.Characters)
                .Where(player => player.UserIdentityId == identityId)
                .Select(player => new PlayerResponse
                {
                    PlayerId = player.Id.Value,
                    CampaignId = player.CampaignId.Value,
                    MemberId = player.MemberId.Value,
                    UserIdentityId = player.UserIdentityId.Value,
                    Characters = player.Characters.Select(character => new CharacterResponse
                    {
                        CharacterId = character.Id.Value,
                        PlayerId = character.PlayerId.Value,
                        IsActive = character.IsActive
                    }).ToList()
                }).ToListAsync(cancellationToken);
            
            var result = Result<IReadOnlyCollection<PlayerResponse>>.Success(
                Payload<IReadOnlyCollection<PlayerResponse>>.Create(players, ""));
            
            return result;
        }
        catch (Exception e)
        {
            var result = Result<IReadOnlyCollection<PlayerResponse>>.Failure(
                Error.InternalServerError(e.Message));
            
            return result;
        }
    }
}