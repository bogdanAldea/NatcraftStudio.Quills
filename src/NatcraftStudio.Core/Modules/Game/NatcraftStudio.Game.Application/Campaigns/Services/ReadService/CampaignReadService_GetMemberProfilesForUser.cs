using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services.ReadService;

public partial class CampaignReadService
{
    public Task<Result<IReadOnlyCollection<MemberResponse>>> GetUserMemberProfilesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var identityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

            var campaigns = _gameDbContext.Campaigns
                .AsNoTracking()
                .Include(campaign => campaign.Members)
                .Where(campaign =>
                    campaign.Members.Any(member =>
                        member.UserIdentityId == identityId &&
                        (member.Role == MemberRoleCode.GameMaster ||
                         campaign.Publication == PublicationCode.ToPublished)
                    )
                );
            
            var result = new List<MemberResponse>();

            foreach (var campaign in campaigns)
            {
                var members = campaign.Members.Where(member => member.UserIdentityId == identityId);
                
                foreach (var member in  members)
                {
                    var memberResponse = _campaignAggregateConverter.From(member);
                    result.Add(memberResponse);
                }
            }
            
            return Task.FromResult(Result<IReadOnlyCollection<MemberResponse>>.Success(
                Payload<IReadOnlyCollection<MemberResponse>>.Create(result, "")));
        }
        catch (Exception e)
        {
            return Task.FromResult(Result<IReadOnlyCollection<MemberResponse>>.Failure(
                Error.InternalServerError(e.Message)));
        }
    }
}