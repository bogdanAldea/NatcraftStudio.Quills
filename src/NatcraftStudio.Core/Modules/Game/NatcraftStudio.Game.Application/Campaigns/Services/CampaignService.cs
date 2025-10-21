using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Campaigns.Converters;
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
    private readonly UnitOfWork<IGameDbContext> _unitOfWork;
    private readonly IGameDbContext _context;
    private readonly IUserSessionService _userSessionService;
    private readonly ICampaignConverter _campaignConverter;
    private readonly ICampaignAggregateValidator _aggregateValidator;
    private readonly IFileStorageService _fileStorageService;

    public CampaignService(
        ICampaignRepository campaignRepository,
        IPlayerRepository playerRepository,
        UnitOfWork<IGameDbContext> unitOfWork, 
        IGameDbContext context, 
        IUserSessionService userSessionService, 
        ICampaignConverter campaignConverter, 
        ICampaignAggregateValidator aggregateValidator,
        IFileStorageService fileStorageService)
    {
        _campaignRepository = campaignRepository;
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _userSessionService = userSessionService;
        _campaignConverter = campaignConverter;
        _aggregateValidator = aggregateValidator;
        _fileStorageService = fileStorageService;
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