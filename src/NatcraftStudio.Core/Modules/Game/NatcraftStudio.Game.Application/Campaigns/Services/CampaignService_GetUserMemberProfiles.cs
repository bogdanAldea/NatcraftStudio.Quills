using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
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
                    var role = 
                        Member.MemberRoleCodes.Single(role => role.Value == member.Role);

                    var memberResponse = new MemberResponse
                    {
                        MemberId = member.Id.Value,
                        UserIdentityId = member.UserIdentityId.Value,
                        CampaignId = campaign.Id.Value,
                        MemberRole = new IntVerbose
                        {
                            Name = role.Name,
                            Value = (int)role.Value,
                        }
                    };
                    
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