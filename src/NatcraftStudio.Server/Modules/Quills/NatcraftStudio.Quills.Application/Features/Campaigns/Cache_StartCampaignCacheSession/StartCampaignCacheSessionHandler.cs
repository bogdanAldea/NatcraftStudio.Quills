using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_StartCampaignCacheSession;

public class StartCampaignCacheSessionHandler : IBaseCommandHandler<StartCampaignCacheSessionCommand, CampaignCacheResponse>
{
    private readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;
    private readonly IQuillsConverter _converter;

    public StartCampaignCacheSessionHandler(BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, IQuillsConverter converter)
    {
        _cache = cache;
        _converter = converter;
    }

    public async Task<Result<CampaignCacheResponse>> Handle(StartCampaignCacheSessionCommand request, CancellationToken cancellationToken)
    {
        await _cache.ClearAsync();
        
        var progress = new CampaignProgressModel
        {
            SessionId = Guid.NewGuid().ToString(),
            ValidatingStep = CampaignStepCode.Profile,
            NextStep = CampaignStepCode.Profile,
            CompletedSteps = new List<CampaignStepCode>(),
            IsComplete = false
        };

        await _cache.StartAsync(progress);
        
        CampaignCacheResponse response = _converter.From(progress);
        
        return Result<CampaignCacheResponse>.Success(response);
    }
}