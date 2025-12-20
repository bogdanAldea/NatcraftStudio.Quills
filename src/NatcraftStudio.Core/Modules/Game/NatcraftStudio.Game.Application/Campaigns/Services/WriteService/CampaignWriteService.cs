using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;
using NatcraftStudio.Game.Application.Campaigns.Validators.Composite;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Application.Campaigns.Services.WriteService;

public partial class CampaignWriteService : ICampaignWriteService
{
    private readonly ICampaignAggregateConverter _campaignAggregateConverter;
    private readonly ICampaignAggregateValidator _aggregateValidator;
    private readonly ICampaignAggregateRepository _campaignAggregateRepository;
    private readonly IPlayerAggregateRepository _playerAggregateRepository;
    private readonly IGameUnitOfWork _gameUnitOfWork;
    private readonly IUserSessionService _userSessionService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IGameDbContext _gameDbContext;

    public CampaignWriteService(
        ICampaignAggregateConverter campaignAggregateConverter, 
        ICampaignAggregateValidator aggregateValidator, 
        ICampaignAggregateRepository campaignAggregateRepository, 
        IPlayerAggregateRepository playerAggregateRepository, 
        IGameUnitOfWork gameUnitOfWork, 
        IUserSessionService userSessionService, 
        IFileStorageService fileStorageService, 
        IGameDbContext gameDbContext)
    {
        _campaignAggregateConverter = campaignAggregateConverter;
        _aggregateValidator = aggregateValidator;
        _campaignAggregateRepository = campaignAggregateRepository;
        _playerAggregateRepository = playerAggregateRepository;
        _gameUnitOfWork = gameUnitOfWork;
        _userSessionService = userSessionService;
        _fileStorageService = fileStorageService;
        _gameDbContext = gameDbContext;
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
    
    private Result<T> HandleSuccess<T>(T value, string message)
    {
        return Result<T>.Success(
            Payload<T>.Create(value, message));
    }
    
    private Result<T> HandleNotFoundFailure<T>(string message)
    {
        return Result<T>.Failure(Error.NotFoundError(message));
    }

    private Result<T> HandleInternalServerError<T>(Exception exception)
    {
        return Result<T>.Failure(Error.InternalServerError(exception.Message, exception));
    }

    private Result<T> HandleValidationFailed<T>(DomainInvariantException exception)
    {
        return Result<T>.Failure(Error.ValidationError(exception.Message, exception));
    }
}