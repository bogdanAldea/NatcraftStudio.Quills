using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<PagedSentInviteResponse>> GetSentInvitesAsync(
        Guid campaignIdGuid, 
        PagedCampaignRequest request, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);
        
        var campaign = await _context.Campaigns
            .AsNoTracking()
            .Include(campaign => campaign.Invites)
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
        
        if (campaign is null)
            return HandleNotFoundFailure<PagedSentInviteResponse>("Campaign was not found.");

        var sendInvites = campaign.Invites
            .Select(invite => new SentInviteResponse
            {
                InviteId = invite.Id.Value,
                CampaignId = invite.CampaignId.Value,
                EmailAddress = invite.InvitedPersonEmail,
                Status = _campaignConverter.FromInviteStatusDomain(Invite.InviteStatusCodes
                    .Single(code => code.Value == invite.StatusCode)),
                CampaignRole = _campaignConverter.FromMemberRoleDomain(Member.MemberRoleCodes
                    .Single(code => code.Value == invite.MemberRoleCode))
            })
            .AsQueryable();

        var result = new PagedSentInviteResponse
        {
            CurrentPage = request.CurrentPage,
            PageSize = request.PageSize,
            TotalResultCount = sendInvites.Count(),
            Results = sendInvites.Paginate(
                new PagedRequest { PageSize = request.PageSize, CurrentPage = request.CurrentPage })
                .ToList()
        };
            
        
        return Result<PagedSentInviteResponse>.Success(
            Payload<PagedSentInviteResponse>.Create(result, "Invites retrieved successfully"));
    }
}