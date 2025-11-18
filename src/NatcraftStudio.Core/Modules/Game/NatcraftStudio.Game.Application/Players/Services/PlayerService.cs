using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Contracts.Players.Services;

namespace NatcraftStudio.Game.Application.Players.Services;

public partial class PlayerService : IPlayerService
{
    private readonly IGameDbContext _dbContext;
    private readonly IUserSessionService _userSessionService;

    public PlayerService(IGameDbContext dbContext, IUserSessionService userSessionService)
    {
        _dbContext = dbContext;
        _userSessionService = userSessionService;
    }
}