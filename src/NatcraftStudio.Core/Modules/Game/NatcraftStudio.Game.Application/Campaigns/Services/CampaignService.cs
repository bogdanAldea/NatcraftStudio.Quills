using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Campaigns.Converters;
using NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;
using NatcraftStudio.Game.Application.Campaigns.Validators.Composite;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService : ICampaignService
{
    private readonly ICampaignRepository _campaignRepository;
    private readonly IPlayerRepository _playerRepository;
    private readonly IGameUnitOfWork _unitOfWork;
    private readonly IGameDbContext _context;
    private readonly IUserSessionService _userSessionService;
    private readonly IGameDomainConverter _gameDomainConverter;
    private readonly ICampaignAggregateValidator _aggregateValidator;
    private readonly IFileStorageService _fileStorageService;

    public CampaignService(
        ICampaignRepository campaignRepository,
        IPlayerRepository playerRepository,
        IGameUnitOfWork unitOfWork, 
        IGameDbContext context, 
        IUserSessionService userSessionService, 
        ICampaignAggregateValidator aggregateValidator,
        IFileStorageService fileStorageService, 
        IGameDomainConverter gameDomainConverter)
    {
        _campaignRepository = campaignRepository;
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _userSessionService = userSessionService;
        _aggregateValidator = aggregateValidator;
        _fileStorageService = fileStorageService;
        _gameDomainConverter = gameDomainConverter;
    }

    private Result<T> HandleSuccess<T>(T value, string message)
    {
        return Result<T>.Success(
            Payload<T>.Create(value, message));
    }
    
    private Result<T> HandleNotFoundFailure<T>(string message)
    {
        return Result<T>.Failure(Error.NotFoundError(message));
    }

    private Result<T> HandleInternalServerError<T>(string message)
    {
        return Result<T>.Failure(Error.InternalServerError(message));
    }
    
    private async Task<Campaign?> GetCampaignById(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _context.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
    
    private async Task<Campaign?> GetCampaignWithInvitesAsync(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _context.Campaigns
            .Include(campaign => campaign.Invites)
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
}