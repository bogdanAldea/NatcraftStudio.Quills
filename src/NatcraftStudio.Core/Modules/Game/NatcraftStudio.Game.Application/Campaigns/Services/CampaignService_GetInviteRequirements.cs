using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Campaigns.Validations.Invites;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<InviteRequirementResponse>> GetInviteRequirementsAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);
        
        var campaign = await _context.Campaigns
            .AsNoTracking()
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);

        if (campaign is null)
            return HandleNotFoundFailure<InviteRequirementResponse>("Campaign could not be found.");

        var requirements = new InviteRequirementResponse
        {
            EmailAddressRequirement = GetEmailAddressRequirement(),
            CampaignRoleRequirement = GetCampaignRoleRequirement(campaign)
        };
        
        return Result<InviteRequirementResponse>.Success(
            Payload<InviteRequirementResponse>.Create(requirements, "Requirements build successfully."));
    }

    private EmailPropertyRequirement GetEmailAddressRequirement()
    {
        return new EmailPropertyRequirement()
            .Required(InviteValidationMessages.EmailAddress.IsRequiredMessage)
            .AsEmailAddress(InviteValidationMessages.EmailAddress.NotValidEmailMessage);
    }

    private CollectionPropertyRequirement<IntVerbose> GetCampaignRoleRequirement(Campaign campaign)
    {
        var options = Member.MemberRoleCodes
            .Where(code => 
                    campaign.Mode == ModeCode.CampaignMode || 
                    code.Value != MemberRoleCode.GameMaster                               
            )
            .Select(code => _campaignConverter.FromMemberRoleDomain(code))  
            .ToList();
        
        return new CollectionPropertyRequirement<IntVerbose>()
            .Required(InviteValidationMessages.CampaignRole.IsRequiredMessage)
            .WithOptions(options);
    }
}