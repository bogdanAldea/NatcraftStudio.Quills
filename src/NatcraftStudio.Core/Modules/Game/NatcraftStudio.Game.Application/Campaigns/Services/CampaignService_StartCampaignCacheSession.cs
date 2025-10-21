using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService 
{
    public async Task<Result<string>> StartCampaignCacheSessionAsync()
    {
        await _progressCacheService.ClearAsync();

        var requiredSteps = Campaign.CreationStepCodes
            .Where(step => step.IsRequired)
            .Where(step => step.Value != CampaignCreationStepCode.None)
            .Select<VerboseRequired<CampaignCreationStepCode>, IntVerbose>(step => _campaignConverter.FromStepDomain(step))
            .ToList();
        
        var progress = new CampaignProgressModel
        {
            SessionId = Guid.NewGuid().ToString(),
            ValidatingStep = CampaignCreationStepCode.None,
            NextStep = CampaignCreationStepCode.Profile,
            CompletedSteps = new List<CampaignCreationStepCode>(),
            RequiredSteps = requiredSteps,
            IsComplete = false
        };

        await _progressCacheService.StartAsync(progress);
        
        return Result<string>.Success(
            Payload<string>.Create(progress.SessionId, "Campaign Cache Session Started."));
    }
}