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
        var campaignId = new CampaignId(campaignIdGuid);
        
        var campaignToEdit = await _context.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);

        var requirements = new CampaignRequirementResponse
        {
            TitleRequirement = GetTitleRequirement(campaignToEdit),
            SynopsisRequirement = GetSynopsisRequirement(campaignToEdit),
            PictureRequirement = GetPictureRequirement(campaignToEdit),
            TagsRequirement = GetTagsRequirement(campaignToEdit),
            ModeRequirement = GetModeRequirement(campaignToEdit),
            PublicationRequirement = GetPublicationRequirement(campaignToEdit)
        };
        
        var result = Result<CampaignRequirementResponse>.Success(
            Payload<CampaignRequirementResponse>.Create(requirements, "Requirements received"));
        
        return await Task.FromResult(result);
    }

    private StringPropertyRequirement GetTitleRequirement(Campaign? campaign)
    {
        var titleRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Title.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Title.MinLength,
                CampaignValidationMessages.Title.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Title.MaxLength,
                CampaignValidationMessages.Title.MaxLengthExceededMessage);
        
        if (campaign is not null)
            titleRequirement.WithValue(campaign.Title);
        
        return titleRequirement;
    }

    private StringPropertyRequirement GetSynopsisRequirement(Campaign? campaign)
    {
        var synopsisRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Synopsis.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Synopsis.MinLength,
                CampaignValidationMessages.Synopsis.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Synopsis.MaxLength,
                CampaignValidationMessages.Synopsis.MaxLengthExceededMessage);
        
        if (campaign is not null)
            synopsisRequirement.WithValue(campaign.Synopsis);
        
        return synopsisRequirement;
    }

    private StringPropertyRequirement GetTagsRequirement(Campaign? campaign)
    {
        var tagsRequirement = new StringPropertyRequirement()
            .Required(CampaignValidationMessages.Tags.IsRequiredMessage)
            .WithMinimumLength(
                CampaignValidationConstants.Tags.MinLength, 
                CampaignValidationMessages.Tags.MinLengthNotReachedMessage)
            .WithMaximumLength(
                CampaignValidationConstants.Tags.MaxLength,
                CampaignValidationMessages.Tags.MaxLengthExceededMessage);
        
        if (campaign is not null)
            tagsRequirement.WithValue(string.Join(", ", campaign.Tags.Select(tag => tag.Value)));
        
        return tagsRequirement;
    }

    private FilePropertyRequirement GetPictureRequirement(Campaign? campaign)
    {
        var pictureRequirement = new FilePropertyRequirement()
            .Required(CampaignValidationMessages.Picture.IsRequiredMessage);
        
        if (campaign is not null) 
            pictureRequirement = new FilePropertyRequirement()
                .WithUrl($"{_fileStorageService.GetLocation()}{campaign.PictureUrl}");
        
        return pictureRequirement;
    }

    private CollectionPropertyRequirement<IntVerbose> GetModeRequirement(Campaign? campaign)
    {
        var options = Campaign.ModeCodes
            .Select(mode => _campaignConverter.FromModeDomain(mode))
            .ToList();
        
        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Mode.IsRequiredMessage)
            .WithOptions(options);

        if (campaign is not null)
        {
            var mode = Campaign.ModeCodes
                .Single(mode => mode.Value == campaign.Mode);
            
            modeRequirement.WithValue(_campaignConverter.FromModeDomain(mode));
        }
        
        return modeRequirement;
    }
    
    private CollectionPropertyRequirement<IntVerbose> GetPublicationRequirement(Campaign? campaign)
    {
        var options = Campaign.PublicationCodes
            .Select(publication => _campaignConverter.FromPublicationDomain(publication))
            .ToList();
        
        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Publication.IsRequiredMessage)
            .WithOptions(options);
        
        if (campaign is not null)
        {
            var publication = Campaign.PublicationCodes
                .Single(code => code.Value == campaign.Publication);
            
            modeRequirement.WithValue(_campaignConverter.FromPublicationDomain(publication));
        }
        
        return modeRequirement;
    }
}