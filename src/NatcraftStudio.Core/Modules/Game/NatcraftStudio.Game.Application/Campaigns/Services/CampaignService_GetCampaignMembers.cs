using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<IReadOnlyCollection<MemberResponse>>> GetCampaignMembersAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken)
    {
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
            var currentUserId = new UserIdentityId(_userSessionService.GetLogInIdentity());
            
            var campaign = await _gameDbContext.Campaigns
                .Include(campaign => campaign.Members)
                .Where(campaign => campaign.Members.Any(member => member.UserIdentityId != currentUserId))
                .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
            
            if (campaign is null)
                return HandleNotFoundFailure<IReadOnlyCollection<MemberResponse>>("Campaign not found");

            var result = campaign.Members
                .Select(member =>
                {
                    var role = Member.MemberRoleCodes
                        .Single(role => role.Value == member.Role);

                    return new MemberResponse
                    {
                        MemberId = member.Id.Value,
                        UserIdentityId = member.UserIdentityId.Value,
                        CampaignId = member.CampaignId.Value,
                        MemberRole = new IntVerbose
                        {
                            Name = role.Name,
                            Value = (int)role.Value
                        }
                    };
                })
                .ToList();
            
            return Result<IReadOnlyCollection<MemberResponse>>.Success(
                Payload<IReadOnlyCollection<MemberResponse>>.Create(result, ""));
        }
        catch (Exception e)
        {
            return Result<IReadOnlyCollection<MemberResponse>>.Failure(
                Error.InternalServerError(e.Message));
        }
    }
}