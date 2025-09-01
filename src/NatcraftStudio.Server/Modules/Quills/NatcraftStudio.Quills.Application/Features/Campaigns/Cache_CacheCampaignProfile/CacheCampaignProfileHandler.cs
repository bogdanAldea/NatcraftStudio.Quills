using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignProfile;

public class CacheCampaignProfileHandler
    : BaseCampaignCacheHandler<CacheCampaignProfileCommand, CampaignStepCode, CampaignProgressModel, CampaignCacheResponse>
{
    public CacheCampaignProfileHandler(
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, 
        IQuillsConverter converter) : base(cache, converter) {}

    protected override CampaignStepCode CurrentlySavingStep => CampaignStepCode.Profile;
    
    protected override EnumVerboseRequired<CampaignStepCode>[] SupportedSteps => Campaign.Steps;
    
    protected override CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _converter.From(progress);
    }

    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignProfileCommand request)
    {
        progress.Title = request.Title;
        progress.Synopsys = request.Synopsys;
        progress.Tags = request.Tags;
        progress.NextStep = CampaignStepCode.Picture;
    }
}