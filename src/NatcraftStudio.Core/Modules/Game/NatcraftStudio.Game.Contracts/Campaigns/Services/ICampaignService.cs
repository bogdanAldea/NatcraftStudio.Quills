using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignService
{
    Task<Result<string>> StartCampaignCacheSessionAsync();

    Task<Result<bool>> ClearCampaignCacheSessionAsync();
    
    Task<Result<CampaignCacheResponse?>> CheckCampaignCacheSessionAsync();
    
    Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> CreateNewCampaignAsync(
        CancellationToken cancellationToken);

    Task<Result<Guid>> EditCampaignAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignIdGuid,
        CampaignActivityRequest request,
        CancellationToken cancellationToken);

    Task<Result<bool>> DeleteCampaignAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken);
    
    Task<Result<PagedCampaignResponse>> GetCampaignsForUserAsync(
        PagedCampaignRequest request, 
        CancellationToken cancellationToken);

    Task<Result<CampaignCacheResponse>> CacheCampaignProfileAsync(
        CampaignProfileRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<CampaignCacheResponse>> CacheCampaignPictureAsync(
        CampaignPictureRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> SendInviteAsync(
        Guid campaignId,
        NewInviteRequest request, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> AcceptInviteAsync(
        InviteStatusRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> DeclineInviteAsync(
        InviteStatusRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> RetractInviteAsync(
        InviteStatusRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ResendInviteAsync(
        InviteStatusRequest request,
        CancellationToken cancellationToken);
}