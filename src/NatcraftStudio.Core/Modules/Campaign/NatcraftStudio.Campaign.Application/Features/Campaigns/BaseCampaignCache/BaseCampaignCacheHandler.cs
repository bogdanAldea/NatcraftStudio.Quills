using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.BaseCampaignCache;

public abstract class BaseCampaignCacheHandler<TCommand>
    : IBaseCommandHandler<TCommand, CampaignCacheResponse>
    where TCommand : IBaseCommand<CampaignCacheResponse>
{
    private VerboseRequired<CreationStepCode>[] _supportedSteps =>
        Domain.Campaigns.Entities.Campaign.CreationStepCodes;
    
    protected readonly BaseProgressCacheService<CreationStepCode, CampaignProgressModel> _cache;
    protected readonly ICampaignConverter _converter;

    protected BaseCampaignCacheHandler(
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cache, 
        ICampaignConverter converter)
    {
        _cache = cache;
        _converter = converter;
    }
    
    protected abstract CreationStepCode CurrentlySavingStep { get; }


    public async Task<Result<CampaignCacheResponse>> Handle(TCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetProgressModel();
        
        if (progress is null)
            return HandleNotFoundProgress();
        
        HandleStepSaveProcess(progress, request);
        RegisterCompletedStep(progress);
        
        return await HandleSavedStepResult(progress);
    }
    
    protected abstract void HandleStepSaveProcess(
        CampaignProgressModel progress,
        TCommand request);
    
    private async Task<CampaignProgressModel?> GetProgressModel()
    {
        return await _cache.GetAsync();
    }
    
    private Result<CampaignCacheResponse> HandleNotFoundProgress()
    {
        return Result<CampaignCacheResponse>
            .Failure(Error.NotFoundError("Progress could not be found"));
    }
    
    private void RegisterCompletedStep(CampaignProgressModel progress)
    {
        if (progress.CompletedSteps.All(step => step.Value != CurrentlySavingStep))
        {
            var currentRequiredCachingStep = progress.RequiredSteps
                .Single(x => x.Value == CurrentlySavingStep);
            
            progress.CompletedSteps.Add(new EnumVerbose<CreationStepCode>()
            {
                Name = currentRequiredCachingStep.Name,
                Value = currentRequiredCachingStep.Value
            });
        }
    }
    
    private void CheckHasProgressBeenCompleted(CampaignProgressModel progress)
    {
        var requiredStepValues = _supportedSteps
            .Where(step => step.IsRequired)
            .Select(step => step.Value)
            .ToHashSet();

        progress.IsComplete = requiredStepValues.All(
            required => progress.CompletedSteps
                .Any(code => code.Value == required));
    }
    
    private async Task<Result<CampaignCacheResponse>> HandleSavedStepResult(CampaignProgressModel progress)
    {
        await _cache.SetAsync(progress);

        CampaignCacheResponse response = MapToResponse(progress);
        
        return Result<CampaignCacheResponse>.Success(response);
    }
    
    private CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _converter.From(progress);
    }
}