using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Contracts.Players.Responses;
using NatcraftStudio.Game.Contracts.Players.Services;

namespace NatcraftStudio.Game.Application.Players.Services.ReadService;

public partial class PlayerReadService : IPlayerReadService
{
    private readonly IGameDbContext _dbContext;
    private readonly IUserSessionService _userSessionService;

    public PlayerReadService(
        IGameDbContext dbContext, 
        IUserSessionService userSessionService)
    {
        _dbContext = dbContext;
        _userSessionService = userSessionService;
    }
}