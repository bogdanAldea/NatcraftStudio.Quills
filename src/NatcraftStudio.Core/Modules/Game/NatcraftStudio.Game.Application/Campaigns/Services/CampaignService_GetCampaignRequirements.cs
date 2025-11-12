using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Validations;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignRequirementResponse>> GetCampaignRequirementsAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        var titleRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Title.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Title.MinLength,
                CampaignValidationMessages.Title.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Title.MaxLength,
                CampaignValidationMessages.Title.MaxLengthExceededMessage);
        
        var synopsisRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Synopsis.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Synopsis.MinLength,
                CampaignValidationMessages.Synopsis.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Synopsis.MaxLength,
                CampaignValidationMessages.Synopsis.MaxLengthExceededMessage);

        var tagsRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Tags.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Tags.MinLength, 
                CampaignValidationMessages.Tags.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Tags.MaxLength,
                CampaignValidationMessages.Tags.MaxLengthExceededMessage);

        var pictureRequirement = new FilePropertyRequirement()
            .Required(CampaignValidationMessages.Picture.IsRequiredMessage);

        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Mode.IsRequiredMessage)
            .WithOptions(Campaign.ModeCodes.Select(mode => 
                _campaignConverter.FromModeDomain(mode)).ToList());
        
        var publicationRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Mode.IsRequiredMessage)
            .WithOptions(Campaign.PublicationCodes.Select(publication => 
                _campaignConverter.FromPublicationDomain(publication)).ToList());
        
        var campaignId = new CampaignId(campaignIdGuid);
        if (campaignId.Value != Guid.Empty)
        {
            var campaignToEdit = await _context.Campaigns
                .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
            
            if (campaignToEdit is null)
                return HandleNotFoundFailure<CampaignRequirementResponse>("Campaign was not found");

            titleRequirement.WithValue(campaignToEdit.Title);
            synopsisRequirement.WithValue(campaignToEdit.Synopsis);
            tagsRequirement.WithValue("Dark, Fantasy, Adventure");
            pictureRequirement = new FilePropertyRequirement()
                .WithUrl($"{_fileStorageService.GetLocation()}{campaignToEdit.PictureUrl}");
                

            var mode = Campaign.ModeCodes
                .Single(mode => mode.Value == campaignToEdit.Mode);
            modeRequirement.WithValue(_campaignConverter.FromModeDomain(mode));

            var publication = Campaign.PublicationCodes
                .Single(pub => pub.Value == campaignToEdit.Publication);
            publicationRequirement.WithValue(_campaignConverter.FromPublicationDomain(publication));
        }

        var requirements = new CampaignRequirementResponse
        {
            TitleRequirement = titleRequirement,
            SynopsisRequirement = synopsisRequirement,
            PictureRequirement = pictureRequirement,
            TagsRequirement = tagsRequirement,
            ModeRequirement = modeRequirement,
            PublicationRequirement = publicationRequirement
        };
        
        var result = Result<CampaignRequirementResponse>.Success(
            Payload<CampaignRequirementResponse>.Create(requirements, "Requirements received"));
        
        return await Task.FromResult(result);
    }
}