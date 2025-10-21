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
    public async Task<Result<PagedCampaignResponse>> GetCampaignsForUserAsync(
        PagedCampaignRequest request, 
        CancellationToken cancellationToken)
    {
        UserIdentityId userIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

        var campaigns = Queryable
            .Select<Campaign, CampaignResponse>(EntityFrameworkQueryableExtensions
                .Include<Campaign, IReadOnlyCollection<Member>>(_context.Campaigns, campaign => campaign.Members)
                .Where(campaign => campaign.Members.Any(member => member.UserIdentityId == userIdentityId)), campaign => _campaignConverter.From(campaign));

        var result = new PagedCampaignResponse
        {
            CurrentPage = request.PagedRequest.CurrentPage,
            PageSize = request.PagedRequest.PageSize,
            TotalResultCount = await campaigns.CountAsync(cancellationToken),
            Results = campaigns.Paginate(request.PagedRequest).ToList()
        };
        
        return Result<PagedCampaignResponse>.Success(
            Payload<PagedCampaignResponse>.Create(result, "Campaigns retrieved successfully."));
    }
}