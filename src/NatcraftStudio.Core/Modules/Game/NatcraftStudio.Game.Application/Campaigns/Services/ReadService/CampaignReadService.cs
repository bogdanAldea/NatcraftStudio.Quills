using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services.ReadService;

public partial class CampaignReadService : ICampaignReadService
{
    private readonly IGameDbContext _gameDbContext;
    private readonly IUserSessionService _userSessionService;
    private readonly ICampaignAggregateConverter _campaignAggregateConverter;
    private readonly IFileStorageService _fileStorageService;

    public CampaignReadService(
        IGameDbContext gameDbContext, 
        IUserSessionService userSessionService, 
        ICampaignAggregateConverter campaignAggregateConverter, 
        IFileStorageService fileStorageService)
    {
        _gameDbContext = gameDbContext;
        _userSessionService = userSessionService;
        _campaignAggregateConverter = campaignAggregateConverter;
        _fileStorageService = fileStorageService;
    }
    
    private async Task<Campaign?> GetCampaignById(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _gameDbContext.Campaigns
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

    private Result<T> HandleInternalServerError<T>(string message)
    {
        return Result<T>.Failure(Error.InternalServerError(message));
    }
}