using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignService
{
    Task<Result<string>> StartCampaignCacheSession();

    Task<Result<bool>> ClearCampaignCacheSession();
    
    Task<Result<CampaignCacheResponse?>> CheckCampaignCacheSession();
    
    Task<Result<Guid>> CreateNewCampaign(
        CancellationToken cancellationToken);

    Task<Result<Guid>> EditCampaign(
        Guid campaignId,
        CancellationToken cancellationToken);
    
    Task<Result<PagedCampaignResponse>> GetCampaignsForUser(
        PagedGetCampaignRequest request, 
        CancellationToken cancellationToken);

    Task<Result<CampaignCacheResponse>> CacheCampaignProfile(
        CacheCampaignProfileRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<CampaignCacheResponse>> CacheCampaignPicture(
        CacheCampaignPictureRequest request,
        CancellationToken cancellationToken);
}