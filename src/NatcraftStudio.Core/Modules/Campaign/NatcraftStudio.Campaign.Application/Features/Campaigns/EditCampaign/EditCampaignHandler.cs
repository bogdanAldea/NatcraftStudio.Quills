using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Repositories;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.EditCampaign;

public class EditCampaignHandler : IBaseCommandHandler<EditCampaignCommand, Guid>
{
    private readonly ICampaignDbContext _context;
    private readonly ICampaignRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly BaseProgressCacheService<CreationStepCode, CampaignProgressModel> _cacheService;

    public EditCampaignHandler(
        ICampaignRepository repository, 
        IUnitOfWork unitOfWork, 
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cacheService, 
        ICampaignDbContext context)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
        _context = context;
    }

    public async Task<Result<Guid>> Handle(EditCampaignCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();
        
        var campaign = await 
            GetCampaignForEdit(new CampaignId(request.CampaignId), cancellationToken);
        
        if (campaign is null)
            return HandleWhenCampaignNotFound();
        
        var edited = 
            ProcessCampaignChanges(campaign, progress);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<Guid>.Success(edited.Id.Value);
    }
    
    private async Task<CampaignProgressModel?> GetCampaignProgressModel()
    {
        return await _cacheService.GetAsync();
    }
    
    private Result<Guid> HandleCampaignProgressNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Progress could not be found."));
    }
    
    private async Task<Domain.Campaigns.Entities.Campaign?> GetCampaignForEdit(CampaignId campaignId, CancellationToken cancellationToken)
    {
        return await _context.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
    }
    
    private Result<Guid> HandleWhenCampaignNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Campaign could not be found."));
    }
    
    private Domain.Campaigns.Entities.Campaign ProcessCampaignChanges(
        Domain.Campaigns.Entities.Campaign campaign, 
        CampaignProgressModel progressModel)
    {
        var buildModel = new CampaignBuildModel
        {
            Title = progressModel.Title!,
            Synopsis = progressModel.Synopsys,
            PictureUrl = progressModel.Picture!.Url,
            Tags = progressModel.Tags!,
            Mode = progressModel.Mode!.Value,
            Publication = progressModel.Publication!.Value,
        };
        
        var edited = campaign.Update(buildModel);
        _repository.UpdateCampaign(edited);
        
        return edited;
    }
}