using NatcraftStudio.Infrastructure.Internal.IdentityModule;
using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_CreateCampaign;

public class CreateCampaignHandler : IBaseCommandHandler<CreateCampaignCommand, Guid>
{
    private readonly IQuillsDbContext _context;
    private readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;
    private readonly IIdentityInternalContext _identityApi;

    public CreateCampaignHandler(
        IQuillsDbContext context, 
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, 
        IIdentityInternalContext identityApi)
    {
        _context = context;
        _cache = cache;
        _identityApi = identityApi;
    }

    public async Task<Result<Guid>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();
        
        Campaign campaign = await CreateCampaign(progress, cancellationToken);
        
        Result<Guid> result = HandleCampaignCreationProcessSuccessful(campaign);

        return result;
    }
    
    private async Task<CampaignProgressModel?> GetCampaignProgressModel()
    {
        return await _cache.GetAsync();
    }
    
    private static Result<Guid> HandleCampaignProgressNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Progress could not be found."));
    }
    
    private async Task<Campaign> CreateCampaign(CampaignProgressModel progressModel, CancellationToken cancellationToken)
    {
        var campaign = await Campaign.Create(progressModel, cancellationToken);
        
        await _context.CreateNewCampaign(campaign, cancellationToken);
        await _cache.ClearAsync();
        
        return campaign;
    }
    
    private async Task<AccountInternalResponse?> GetUserAccount(CancellationToken cancellationToken)
    {
        return await _identityApi.GetAccountOfCurrentUser(cancellationToken);
    }
    
    private static Result<Guid> HandleCampaignCreationProcessSuccessful(Campaign campaign)
    {
        return Result<Guid>.Success(campaign.Id.Value);
    }
}