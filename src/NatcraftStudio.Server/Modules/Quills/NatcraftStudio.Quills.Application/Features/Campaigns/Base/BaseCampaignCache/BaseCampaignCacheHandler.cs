using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;

public abstract class BaseCampaignCacheHandler<TCommand, TStep, TProgress, TResponse>
    : IBaseCommandHandler<TCommand, TResponse>
    where TCommand : IBaseCommand<TResponse> 
    where TProgress : BaseProgressModel<TStep> 
    where TStep : Enum
{
    protected readonly BaseProgressCacheService<TStep, TProgress> _cache;
    protected readonly IQuillsConverter _converter;

    protected BaseCampaignCacheHandler(
        BaseProgressCacheService<TStep, TProgress> cache, 
        IQuillsConverter converter)
    {
        _cache = cache;
        _converter = converter;
    }

    protected abstract TStep CurrentlySavingStep { get; }
    
    protected abstract EnumVerboseRequired<TStep>[] SupportedSteps { get; }
    
    protected abstract TResponse MapToResponse(TProgress progress);
    
    protected abstract void HandleStepSaveProcess(
        TProgress progress,
        TCommand request);
    
    public async Task<Result<TResponse>> Handle(TCommand request, CancellationToken cancellationToken)
    {
        TProgress? progress = await GetProgressModel();
        
        if (progress is null)
            return HandleNotFoundProgress();
        
        RegisterCompletedStep(progress);
        
        return await HandleSavedStepResult(progress);
    }
    
    private async Task<TProgress?> GetProgressModel()
    {
        return await _cache.GetAsync();
    }
    
    private Result<TResponse> HandleNotFoundProgress()
    {
        return Result<TResponse>
            .Failure(Error.NotFoundError("Progress could not be found"));
    }
    
    private void RegisterCompletedStep(TProgress progress)
    {
        if (!progress.CompletedSteps.Contains(CurrentlySavingStep))
            progress.CompletedSteps.Add(CurrentlySavingStep);
    }
    
    private void CheckHasProgressBeenCompleted(TProgress progress)
    {
        var requiredStepValues = SupportedSteps
            .Where(step => step.IsRequired)
            .Select(step => step.Value).ToHashSet();

        progress.IsComplete = requiredStepValues.All(step => progress.CompletedSteps.Contains(step));
    }
    
    private async Task<Result<TResponse>> HandleSavedStepResult(TProgress progress)
    {
        await _cache.SetAsync(progress);

        TResponse response = MapToResponse(progress);
        
        return Result<TResponse>.Success(response);
    }
}