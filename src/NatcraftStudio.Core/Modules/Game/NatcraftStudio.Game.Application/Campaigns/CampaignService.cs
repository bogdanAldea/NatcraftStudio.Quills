using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Application.Campaigns;

public partial class CampaignService : ICampaignService
{
    protected readonly ICampaignRepository _campaignRepository;
    protected readonly IPlayerRepository _playerRepository;
    protected readonly UnitOfWork<IGameDbContext> _unitOfWork;
    protected readonly IGameDbContext _context;
    protected readonly IUserSessionService _userSessionService;


    public CampaignService(
        ICampaignRepository campaignRepository,
        IPlayerRepository playerRepository,
        UnitOfWork<IGameDbContext> unitOfWork, 
        IGameDbContext context, 
        IUserSessionService userSessionService)
    {
        _campaignRepository = campaignRepository;
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _userSessionService = userSessionService;
    }
}