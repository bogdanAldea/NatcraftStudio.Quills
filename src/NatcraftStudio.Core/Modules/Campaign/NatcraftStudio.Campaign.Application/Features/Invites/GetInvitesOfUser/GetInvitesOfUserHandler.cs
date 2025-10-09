using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Contracts.Invites.Responses;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Campaign.Application.Features.Invites.GetInvitesOfUser;

public class GetInvitesOfUserHandler : IBaseCollectionQueryHandler<GetInvitesOfUserQuery, InviteResponse>
{
    private readonly ICampaignDbContext _context;
    private readonly IUserSessionService _userSessionService;

    public GetInvitesOfUserHandler(
        ICampaignDbContext context, 
        IUserSessionService userSessionService)
    {
        _context = context;
        _userSessionService = userSessionService;
    }

    public async Task<Result<IReadOnlyCollection<InviteResponse>>> Handle(GetInvitesOfUserQuery request, CancellationToken cancellationToken)
    {
        var userEmail = _userSessionService.GetEmail();
        var invites = await _context.GetInvitesOfUserAsync(userEmail, cancellationToken);
        var campaigns = await _context.GetCampaignsAsync(cancellationToken);

        var results = await invites.Join(
                campaigns,
                invite   => invite.CampaignId,
                campaign => campaign.Id,
                (invite, campaign) => new InviteResponse
                {
                    InviteId       = invite.Id.Value,
                    CampaignId     = invite.CampaignId.Value,
                    CampaignTitle  = campaign.Title,
                    Status = new IntVerbose
                    {
                        Name  = Invite.InviteStatusCodes.First(code => code.Value == invite.StatusCode).Name,
                        Value = (int)Invite.InviteStatusCodes.First(code => code.Value == invite.StatusCode).Value
                    }
                })
                .ToListAsync(cancellationToken);

        return Result<IReadOnlyCollection<InviteResponse>>.Success(results);
    }
}