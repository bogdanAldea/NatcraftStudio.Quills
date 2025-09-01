using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignProfile;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignSettings;

public class CacheCampaignSettingHandler
    : BaseCampaignCacheHandler<CacheCampaignSettingsCommand, CampaignStepCode, CampaignProgressModel, CampaignCacheResponse>
{
    public CacheCampaignSettingHandler(
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> 
            cache, IQuillsConverter converter) : base(cache, converter) {}

    protected override CampaignStepCode CurrentlySavingStep => CampaignStepCode.Settings;
    protected override EnumVerboseRequired<CampaignStepCode>[] SupportedSteps => Campaign.Steps;
    protected override CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _converter.From(progress);
    }

    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignSettingsCommand request)
    {
        progress.Publication = _converter.FromPublication(request.Publication);
        progress.Mode = _converter.FromMode(request.Mode);
        progress.NextStep = CampaignStepCode.None;
    }
}