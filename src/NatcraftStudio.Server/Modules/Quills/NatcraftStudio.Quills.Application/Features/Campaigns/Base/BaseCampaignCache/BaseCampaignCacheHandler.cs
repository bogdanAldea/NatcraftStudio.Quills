using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;

public abstract class BaseCampaignCacheHandler<TCommand>
    : IBaseCommandHandler<TCommand, CampaignCacheResponse>
    where TCommand : IBaseCommand<CampaignCacheResponse>
{
    protected readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;
    protected readonly IQuillsConverter _converter;

    protected BaseCampaignCacheHandler(
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, 
        IQuillsConverter converter)
    {
        _cache = cache;
        _converter = converter;
    }

    protected abstract CampaignStepCode CurrentlySavingStep { get; }

    private EnumVerboseRequired<CampaignStepCode>[] SupportedSteps => Campaign.Steps;

    private CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _converter.From(progress);
    }
    
    protected abstract void HandleStepSaveProcess(
        CampaignProgressModel progress,
        TCommand request);
    
    public async Task<Result<CampaignCacheResponse>> Handle(TCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetProgressModel();
        
        if (progress is null)
            return HandleNotFoundProgress();
        
        HandleStepSaveProcess(progress, request);
        RegisterCompletedStep(progress);
        
        return await HandleSavedStepResult(progress);
    }
    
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
        if (progress.CompletedSteps.All(x => x.Value != CurrentlySavingStep))
        {
            progress.CompletedSteps.Add(progress.RequiredSteps
                .Single(x => x.Value == CurrentlySavingStep));
        }
    }
    
    private void CheckHasProgressBeenCompleted(CampaignProgressModel progress)
    {
        var requiredStepValues = SupportedSteps
            .Where(step => step.IsRequired)
            .Select(step => step.Value).ToHashSet();

        progress.IsComplete = requiredStepValues.All(step => progress.CompletedSteps
            .Any(x => x.Value == CurrentlySavingStep));
    }
    
    private async Task<Result<CampaignCacheResponse>> HandleSavedStepResult(CampaignProgressModel progress)
    {
        await _cache.SetAsync(progress);

        CampaignCacheResponse response = MapToResponse(progress);
        
        return Result<CampaignCacheResponse>.Success(response);
    }
}