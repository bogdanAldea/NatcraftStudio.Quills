using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignCacheResponse>> CacheCampaignProfileAsync(
        CampaignProfileRequest request, 
        CancellationToken cancellationToken)
    {
        var progress = await GetProgressModel();
        
        if (progress is null)
            return HandleProgressNotFoundProgress<CampaignCacheResponse>();
        
        RegisterCompletedStep(progress, CampaignCreationStepCode.Profile);
        
        SetProfile(progress, request);
        
        return await HandleSavedStepResult(progress);
    }

    private void SetProfile(CampaignProgressModel progress, CampaignProfileRequest request)
    {
        progress.Title = request.Title;
        progress.Synopsys = request.Synopsys;
        progress.Tags = request.Themes;
        progress.Mode = _campaignConverter.FromMode(request.Mode);
        progress.Publication = _campaignConverter.FromPublication(request.Publication);
        progress.NextStep = CampaignCreationStepCode.Picture;
        progress.MemberRoleCode = _campaignConverter.FromMemberRole(request.MemberRoleCode);
    }
}