using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services.ReadService;

public partial class CampaignReadService
{
    public async Task<Result<PagedCampaignResponse>> GetCampaignsForUserAsync(
        PagedCampaignRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            UserIdentityId userIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var campaigns = _gameDbContext.Campaigns
                .Include(campaign => campaign.Members)
                .Where(campaign => campaign.Members.Any(member => member.UserIdentityId == userIdentityId))
                .Where(campaign =>
                    campaign.Members.Any(m => m.UserIdentityId == userIdentityId && m.Role == MemberRoleCode.GameMaster)
                    || campaign.Publication == PublicationCode.ToPublished
                )
                .OrderBy(campaign => campaign.Title)
                .Select(campaign => _campaignAggregateConverter.From(campaign, _fileStorageService.GetLocation()));
        
            var result = new PagedCampaignResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = await campaigns.CountAsync(cancellationToken),
                Results = campaigns.Paginate(new PagedRequest{PageSize = request.PageSize, CurrentPage = request.CurrentPage})
                    .ToList()
            };
        
            return HandleSuccess(result, "Campaigns successfully retrieved.");
        }
        catch (Exception e)
        {
            return HandleInternalServerError<PagedCampaignResponse>(e.Message);
        }
    }
}