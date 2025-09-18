using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_EditCampaign;

public class EditCampaignHandler : IBaseCommandHandler<EditCampaignCommand, Guid>
{
    private readonly IQuillsDbContext _context;
    private readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;

    public EditCampaignHandler(
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, 
        IQuillsDbContext context)
    {
        _cache = cache;
        _context = context;
    }

    public async Task<Result<Guid>> Handle(EditCampaignCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgress();
        
        if (progress is null)
            return HandleWhenProgressNotFound();
        
        var campaign = await 
            GetCampaignForEdit(new CampaignId(request.CampaignId), cancellationToken);
        
        if (campaign is null)
            return HandleWhenCampaignNotFound();
        
        Campaign edited = await 
            ProcessCampaignChanges(campaign, progress, cancellationToken);
        
        Result<Guid> result =  HandleCampaignEditProcessSuccess(edited);
        
        return result;
    }
    
    private async Task<CampaignProgressModel?> GetCampaignProgress()
    {
        return await _cache.GetAsync();
    }
    
    private Result<Guid> HandleWhenProgressNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Progress could not be found."));
    }
    
    private async Task<Campaign?> GetCampaignForEdit(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _context.GetCampaignByIdAsync(campaignId);
    }
    
    private Result<Guid> HandleWhenCampaignNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Campaign could not be found."));
    }
    
    private async Task<Campaign> ProcessCampaignChanges(
        Campaign campaign, 
        CampaignProgressModel progressModel, 
        CancellationToken cancellationToken)
    {
        var edited = await campaign.Update(progressModel, cancellationToken);
        await _context.Save(cancellationToken);
        await _cache.ClearAsync();
        
        return edited;
    }
    
    private Result<Guid> HandleCampaignEditProcessSuccess(Campaign campaign)
    {
        return Result<Guid>.Success(campaign.Id.Value);
    }
}