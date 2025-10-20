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
        Guid campaignId, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> CreateNewCampaignAsync(
        CancellationToken cancellationToken);

    Task<Result<Guid>> EditCampaignAsync(
        Guid campaignId,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignId,
        CampaignActivityChangeRequest request,
        CancellationToken cancellationToken);

    Task<Result<bool>> DeleteCampaignAsync(
        Guid campaignId, 
        CancellationToken cancellationToken);
    
    Task<Result<PagedCampaignResponse>> GetCampaignsForUserAsync(
        PagedGetCampaignRequest request, 
        CancellationToken cancellationToken);

    Task<Result<CampaignCacheResponse>> CacheCampaignProfileAsync(
        CacheCampaignProfileRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<CampaignCacheResponse>> CacheCampaignPictureAsync(
        CacheCampaignPictureRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> SendInviteAsync(
        Guid campaignId,
        InviteSendRequest request, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> AcceptInviteAsync(
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> DeclineInviteAsync(
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> RetractInviteAsync(
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ResendInviteAsync(
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken);
}