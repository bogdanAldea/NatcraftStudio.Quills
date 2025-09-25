using NatcraftStudio.Infrastructure.Internal.IdentityModule;
using NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleConstants;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleFailureMessages;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;

public class GetCampaignRequirementsHandler : IBaseQueryHandler<GetCampaignRequirementsQuery, CampaignRequirementsResponse>
{
    private readonly IQuillsDbContext _context;
    private readonly IIdentityInternalContext _identityInternalContext;
    private readonly IQuillsConverter _quillsConverter;

    public GetCampaignRequirementsHandler(IQuillsDbContext context, IIdentityInternalContext identityInternalContext, IQuillsConverter quillsConverter)
    {
        _context = context;
        _identityInternalContext = identityInternalContext;
        _quillsConverter = quillsConverter;
    }

    public async Task<Result<CampaignRequirementsResponse>> Handle(GetCampaignRequirementsQuery request, CancellationToken cancellationToken)
    {
        AccountInternalResponse? account = await _identityInternalContext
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

        List<IntVerbose> modeCodes = Campaign.Modes
            .Select(_quillsConverter.FromModeDomain)
            .ToList();

        List<IntVerbose> publicationCodes = BaseSettings.PublicationCodes
            .Select(_quillsConverter.FromPublicationDomain)
            .ToList();

        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(RuleFailureMessages.CampaignModeIsRequired)
            .WithOptions(modeCodes);

        var publicationRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(RuleFailureMessages.CampaignPublicationIsRequired)
            .WithOptions(publicationCodes);

        var requirements = new CampaignRequirementsResponse
        {
            TitleRequirement = titleRequirement,
            SynopsisRequirement = synopsisRequirement,
            ThemesRequirement = tagsRequirement,
            PictureRequirement = picturesRequirement,
            ModeRequirement = modeRequirement,
            PublicationRequirement = publicationRequirement
        };

        return Result<CampaignRequirementsResponse>.Success(requirements);
    }
}