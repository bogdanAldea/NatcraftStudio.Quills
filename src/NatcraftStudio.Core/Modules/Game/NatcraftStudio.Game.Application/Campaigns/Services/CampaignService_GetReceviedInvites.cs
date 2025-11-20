using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<PagedReceivedInviteResponse>> GetReceivedInvitesAsync(
        PagedInviteRequest request, 
        CancellationToken cancellationToken)
    {
        var userIdentity = new UserIdentityId(_userSessionService.GetLogInIdentity());

        try
        {
            var email = _userSessionService.GetEmail();

            var baseQuery = _gameDbContext.Campaigns
                .AsNoTracking()
                .Where(campaign =>
                    campaign.Invites.Any(invite => invite.InvitedPersonEmail == email))
                .SelectMany(campaign => campaign.Invites
                    .Where(invite => invite.InvitedPersonEmail == email)
                    .Select(invite => new
                {
                    InviteId = invite.Id.Value,
                    CampaignId = campaign.Id.Value,
                    CampaignTitle = campaign.Title,
                    SentByUser = campaign.Members
                        .Where(member => member.Role == MemberRoleCode.GameMaster)
                        .Select(member => member.EmailAddress)
                        .Single(),
                    MemberRoleCode = invite.MemberRoleCode,
                    StatusCode = invite.StatusCode
                }));
            
            var totalCount = await baseQuery.CountAsync(cancellationToken);

            var pageItems = await baseQuery
                .Paginate(new PagedRequest
                {
                    PageSize = request.PageSize,
                    CurrentPage = request.CurrentPage
                })
                .ToListAsync(cancellationToken);
            
            var results = pageItems
                .Select(x => new ReceivedInvitesResponse
                {
                    InviteId = x.InviteId,
                    CampaignId = x.CampaignId,
                    CampaignTitle = x.CampaignTitle,
                    SentByUser = x.SentByUser,
                    CampaignRole = _campaignAggregateConverter.From(
                        Member.MemberRoleCodes.Single(code => code.Value == x.MemberRoleCode)),
                    Status = _campaignAggregateConverter.From(
                        Invite.InviteStatusCodes.Single(code => code.Value == x.StatusCode))
                })
                .ToList();
            
            var result = new PagedReceivedInviteResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = totalCount,
                Results = results
            };
            
            /*var campaigns = _gameDbContext.Campaigns
                .AsNoTracking()
                .Include(campaign => campaign.Invites)
                .Where(campaign =>
                    campaign.Invites.Any(invite => invite.InvitedPersonEmail == _userSessionService.GetEmail()));
            
            var query = campaigns
                .SelectMany(campaign => campaign.Invites.Select(invite => new
                {
                    Campaign = campaign,
                    Invite = invite,
                    SentByUser = campaign.Members
                        .Where(member => member.Role == MemberRoleCode.GameMaster)
                        .Select(member => member.EmailAddress)
                        .Single()
                }));

            var projected = query
                .Select(x => new ReceivedInvitesResponse
                {
                    InviteId = x.Invite.Id.Value,
                    CampaignId = x.Campaign.Id.Value,
                    CampaignTitle = x.Campaign.Title,
                    SentByUser = x.SentByUser,
                    CampaignRole = _campaignAggregateConverter.From(
                        Member.MemberRoleCodes.Single(code => code.Value == x.Invite.MemberRoleCode)),
                    Status = _campaignAggregateConverter.From(
                        Invite.InviteStatusCodes.Single(code => code.Value == x.Invite.StatusCode))
                });
            
            var result = new PagedReceivedInviteResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = await projected.CountAsync(cancellationToken),
                Results = await projected
                    .Paginate(new PagedRequest { PageSize = request.PageSize, CurrentPage = request.CurrentPage })
                    .ToListAsync(cancellationToken)
            };*/

            /*var result = new PagedReceivedInviteResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = await campaigns.CountAsync(cancellationToken),
                Results = await campaigns.SelectMany(campaign => campaign.Invites.Select(invite => new ReceivedInvitesResponse
                {
                    InviteId = invite.Id.Value,
                    CampaignId = campaign.Id.Value,
                    CampaignTitle = campaign.Title,
                    SentByUser = campaign.Members.Single(member => member.Role == MemberRoleCode.GameMaster)
                        .EmailAddress,
                    CampaignRole =
                        _campaignAggregateConverter.From(
                            Member.MemberRoleCodes.Single(code => code.Value == invite.MemberRoleCode)),
                    Status = _campaignAggregateConverter.From(
                        Invite.InviteStatusCodes.Single(code => code.Value == invite.StatusCode))
                }))
                    .Paginate( new PagedRequest { PageSize = request.PageSize, CurrentPage = request.CurrentPage })
                    .ToListAsync(cancellationToken)
            };*/
            
            return Result<PagedReceivedInviteResponse>.Success(
                Payload<PagedReceivedInviteResponse>.Create(result, ""));
        }
        catch (Exception exception)
        {
            return Result<PagedReceivedInviteResponse>.Failure(
                Error.InternalServerError(exception.Message));
        }
    }
}