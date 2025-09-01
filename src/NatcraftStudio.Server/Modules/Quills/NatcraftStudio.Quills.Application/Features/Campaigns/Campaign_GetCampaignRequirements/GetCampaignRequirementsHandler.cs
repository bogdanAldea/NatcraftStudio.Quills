using NatcraftStudio.Identity.Contracts;
using NatcraftStudio.Identity.Contracts.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Contracts.Campaigns.Requests;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleConstants;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleFailureMessages;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;

public class GetCampaignRequirementsHandler : IBaseQueryHandler<GetCampaignRequirementsQuery, CampaignRequirementsResponse>
{
    private readonly IQuillsDbContext _context;
    private readonly IIdentityPublicApi _identityPublicApi;

    public GetCampaignRequirementsHandler(IQuillsDbContext context, IIdentityPublicApi identityPublicApi)
    {
        _context = context;
        _identityPublicApi = identityPublicApi;
    }

    public async Task<Result<CampaignRequirementsResponse>> Handle(GetCampaignRequirementsQuery request, CancellationToken cancellationToken)
    {
        AccountResponse? account = await _identityPublicApi
            .GetAccountOfCurrentUser(cancellationToken);
        
        if (account is null)
            return Result<CampaignRequirementsResponse>
                .Failure(Error.NotFoundError("Account could not be found"));

        var titleRequirement = new StringPropertyRequirement()
            .WithMinimumLength(
                ValidationRulesConstants.CampaignTitleMinimumLength,
                RuleFailureMessages.CampaignTitleMinimumLengthNotReached)
            .WithMaximumLength(
                ValidationRulesConstants.CampaignTitleMaximumLength,
                RuleFailureMessages.CampaignTitleMaximumLengthExceeded)
            .Required(
                RuleFailureMessages.CampaignTitleIsRequired)
            .Disabled(false);
        
        var synopsisRequirement = new StringPropertyRequirement()
            .WithMinimumLength(
                ValidationRulesConstants.CampaignSynopsysMinimumLength,
                RuleFailureMessages.CampaignSynopsisMinimumLengthNotReached)
            .WithMaximumLength(
                ValidationRulesConstants.CampaignSynopsysMaximumLength,
                RuleFailureMessages.CampaignSynopsisMaximumLengthExceeded)
            .Required(
                RuleFailureMessages.CampaignSynopsisIsRequired)
            .Disabled(false);
        
        var tagsRequirement = new StringPropertyRequirement()
            .Required(
                RuleFailureMessages.CampaignThemesIsRequired)
            .Disabled(false);
        
        var picturesRequirement = new StringPropertyRequirement()
            .Required(
                RuleFailureMessages.CampaignPictureIsRequired)
            .Disabled(false);

        var requirements = new CampaignRequirementsResponse
        {
            TitleRequirement = titleRequirement,
            SynopsisRequirement = synopsisRequirement,
            ThemesRequirement = tagsRequirement,
            PictureRequirement = picturesRequirement,
            PublicationRequirement = new CollectionPropertyRequirement<PublicationSettingCode>()
        };

        return Result<CampaignRequirementsResponse>.Success(requirements);
    }
}