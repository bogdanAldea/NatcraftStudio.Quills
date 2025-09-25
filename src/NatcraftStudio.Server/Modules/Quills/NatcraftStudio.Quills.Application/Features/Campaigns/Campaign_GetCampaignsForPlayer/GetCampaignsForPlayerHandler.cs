using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Infrastructure.Internal.IdentityModule;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignsForPlayer;

public class GetCampaignsForPlayerHandler : IBaseQueryHandler<GetCampaignsForPlayerQuery, PagedCampaignDto>
{
    private readonly IQuillsDbContext _quillsContext;
    private readonly IIdentityInternalContext _identityInternalContext;
    private readonly IUserSessionService _userSession;

    public GetCampaignsForPlayerHandler(
        IQuillsDbContext quillsContext, 
        IUserSessionService userSession, 
        IIdentityInternalContext identityInternalContext)
    {
        _quillsContext = quillsContext;
        _userSession = userSession;
        _identityInternalContext = identityInternalContext;
    }

    public async Task<Result<PagedCampaignDto>> Handle(GetCampaignsForPlayerQuery request, CancellationToken cancellationToken)
    {
        var playerProfiles = 
            await _identityInternalContext.GetPlayerProfilesOfAccount(cancellationToken);
        
        var playerIds = 
            playerProfiles
                .Select(player => player.Id)
                .ToList();

        var campaigns = await _quillsContext.GetCampaigns(playerIds, cancellationToken);

        var pagedResult = new PagedCampaignDto
        {
            TotalResultCount = campaigns.Count(),
            PageSize = request.PagedRequest.PageSize,
            CurrentPage = request.PagedRequest.CurrentPage,
            Results = await campaigns.Paginate(request.PagedRequest).Select(campaign => new CampaignDto
            {
                Id = campaign.Id.Value,
                Name = campaign.Profile.Title
            }).ToListAsync(cancellationToken)
        };
        
        return Result<PagedCampaignDto>.Success(pagedResult);
    }
}