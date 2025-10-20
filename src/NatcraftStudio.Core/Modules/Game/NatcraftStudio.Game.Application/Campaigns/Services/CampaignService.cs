using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.__Common.Converters;
using NatcraftStudio.Game.Application.Campaigns.Validators;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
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
    private readonly BaseProgressCacheService<CampaignCreationStepCode, CampaignProgressModel> _progressCacheService;
    private readonly ICampaignConverter _campaignConverter;
    private readonly CampaignAggregateValidator _aggregateValidator;
    private readonly IFileStorageService _fileStorageService;

    public CampaignService(
        ICampaignRepository campaignRepository,
        IPlayerRepository playerRepository,
        UnitOfWork<IGameDbContext> unitOfWork, 
        IGameDbContext context, 
        IUserSessionService userSessionService, 
        BaseProgressCacheService<CampaignCreationStepCode, CampaignProgressModel> progressCacheService, 
        ICampaignConverter campaignConverter, 
        CampaignAggregateValidator aggregateValidator,
        IFileStorageService fileStorageService)
    {
        _campaignRepository = campaignRepository;
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _userSessionService = userSessionService;
        _progressCacheService = progressCacheService;
        _campaignConverter = campaignConverter;
        _aggregateValidator = aggregateValidator;
        _fileStorageService = fileStorageService;
    }
    
    private async Task<CampaignProgressModel?> GetProgressModel()
    {
        return await _progressCacheService.GetAsync();
    }
    
    private Result<Guid> HandleCampaignNotFoundFailure(CampaignId campaignId)
    {
        return Result<Guid>.Failure(Error.NotFoundError($"Campaign with id {campaignId} not found."));
    }
    
    private Result<CampaignCacheResponse> HandleNotFoundProgress()
    {
        return Result<CampaignCacheResponse>
            .Failure(Error.NotFoundError("Progress could not be found"));
    }
    
    private void RegisterCompletedStep(CampaignProgressModel progress, CampaignCreationStepCode currentlySavingStep)
    {
        if (!progress.CompletedSteps.Contains(currentlySavingStep))
            progress.CompletedSteps.Add(currentlySavingStep);
    }
    
    private async Task<Result<CampaignCacheResponse>> HandleSavedStepResult(CampaignProgressModel progress)
    {
        await _progressCacheService.SetAsync(progress);

        CampaignCacheResponse response = MapToResponse(progress);
        
        return Result<CampaignCacheResponse>.Success(
            Payload<CampaignCacheResponse>.Create(response, "Step saved successfully."));
    }

    private CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _campaignConverter.From(progress);
    }
    
    private async Task<CampaignProgressModel?> GetCampaignProgressModel()
    {
        var requiredSteps = Campaign.CreationStepCodes
            .Where(step => step.IsRequired)
            .Where(step => step.Value != CampaignCreationStepCode.None)
            .Select(step => _campaignConverter.FromStepDomain(step))
            .ToList();
        
        var progress = await _progressCacheService.GetAsync();

        return progress;
    }
    
    private async Task<Campaign?> GetCampaignWithInvitesAsync(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _context.Campaigns
            .Include(campaign => campaign.Invites)
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
}