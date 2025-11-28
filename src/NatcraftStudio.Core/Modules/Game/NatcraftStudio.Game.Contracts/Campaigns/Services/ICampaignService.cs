using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignService
{
    Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken);
    
    Task<Result<CampaignRequirementResponse>> GetCampaignRequirementsAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> CreateCampaignAsync(
        CampaignRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> UpdateCampaignAsync(
        Guid campaignIdGuid,
        CampaignRequest request,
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
    
    Task<Result<IReadOnlyCollection<MemberResponse>>> GetUserMemberProfilesAsync(
        CancellationToken cancellationToken);
    
    Task<Result<IReadOnlyCollection<MemberResponse>>> GetCampaignMembersAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken);

    Task<Result<InviteRequirementResponse>> GetInviteRequirementsAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken);

    Task<Result<PagedReceivedInviteResponse>> GetReceivedInvitesAsync(
        PagedInviteRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<PagedSentInviteResponse>> GetSentInvitesAsync(
        Guid campaignIdGuid,
        PagedCampaignRequest request,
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