using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignWriteService
{
    Task<Result<Guid>> CreateCampaignAsync(
        CampaignAddEditRequest addEditRequest,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> UpdateCampaignAsync(
        Guid campaignIdGuid,
        CampaignAddEditRequest addEditRequest,
        CancellationToken cancellationToken);
    
    Task<Result<bool>> DeleteCampaignAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignIdGuid,
        CampaignActivityRequest request,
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