using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignReadService
{
    Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken);
    
    Task<Result<CampaignRequirementResponse>> GetCampaignRequirementsAsync(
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
}