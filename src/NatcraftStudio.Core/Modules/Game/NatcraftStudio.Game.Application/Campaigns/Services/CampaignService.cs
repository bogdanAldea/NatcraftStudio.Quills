using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Campaigns.Converters;
using NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;
using NatcraftStudio.Game.Application.Campaigns.Validators.Composite;
using NatcraftStudio.Game.Contracts.__Common;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService : ICampaignService
{
    private readonly ICampaignAggregateConverter _campaignAggregateConverter;
    private readonly ICampaignAggregateValidator _aggregateValidator;
    private readonly ICampaignAggregateRepository _campaignAggregateRepository;
    private readonly IPlayerAggregateRepository _playerAggregateRepository;
    private readonly IGameUnitOfWork _gameUnitOfWork;
    private readonly IGameDbContext _gameDbContext;
    private readonly IUserSessionService _userSessionService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IInviteNotificationPublisher _inviteNotificationPublisher;

    public CampaignService(
        ICampaignAggregateConverter campaignAggregateConverter,
        ICampaignAggregateRepository campaignAggregateRepository,
        IPlayerAggregateRepository playerAggregateRepository,
        IGameUnitOfWork gameUnitOfWork, 
        IGameDbContext gameDbContext, 
        IUserSessionService userSessionService, 
        ICampaignAggregateValidator aggregateValidator,
        IFileStorageService fileStorageService, 
        IInviteNotificationPublisher inviteNotificationPublisher)
    {
        _campaignAggregateRepository = campaignAggregateRepository;
        _playerAggregateRepository = playerAggregateRepository;
        _gameUnitOfWork = gameUnitOfWork;
        _gameDbContext = gameDbContext;
        _userSessionService = userSessionService;
        _aggregateValidator = aggregateValidator;
        _fileStorageService = fileStorageService;
        _inviteNotificationPublisher = inviteNotificationPublisher;
        _campaignAggregateConverter = campaignAggregateConverter;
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
        return await _gameDbContext.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
    
    private async Task<Campaign?> GetCampaignWithInvitesAsync(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _gameDbContext.Campaigns
            .Include(campaign => campaign.Invites)
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
}