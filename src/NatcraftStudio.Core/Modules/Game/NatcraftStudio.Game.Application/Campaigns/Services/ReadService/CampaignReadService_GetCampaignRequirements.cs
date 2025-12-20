using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Validations;
using NatcraftStudio.Game.Domain.Campaigns.Validations.Campaigns;

namespace NatcraftStudio.Game.Application.Campaigns.Services.ReadService;

public partial class CampaignReadService
{
    public async Task<Result<CampaignRequirementResponse>> GetCampaignRequirementsAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
        
            var campaignToEdit = await _gameDbContext.Campaigns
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

            return result;
        }
        catch (Exception e)
        {
            return Result<CampaignRequirementResponse>.Failure(
                Error.InternalServerError(e.Message));
        }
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

    private ChipPropertyRequirement<string> GetTagsRequirement(Campaign? campaign)
    {
        var tagsRequirement = new ChipPropertyRequirement<string>()
            .Required(CampaignValidationMessages.Tags.IsRequiredMessage);
        
        if (campaign is not null)
            tagsRequirement.WithValue(campaign.Tags.Select(tag => tag.Value).ToList());
        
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
            .Select(mode => _campaignAggregateConverter.From(mode))
            .ToList();
        
        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Mode.IsRequiredMessage)
            .WithOptions(options);

        if (campaign is not null)
        {
            var mode = Campaign.ModeCodes
                .Single(mode => mode.Value == campaign.Mode);
            
            modeRequirement.WithValue(_campaignAggregateConverter.From(mode));
        }
        
        return modeRequirement;
    }
    
    private CollectionPropertyRequirement<IntVerbose> GetPublicationRequirement(Campaign? campaign)
    {
        var options = Campaign.PublicationCodes
            .Select(publication => _campaignAggregateConverter.From(publication))
            .ToList();
        
        var modeRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .Required(CampaignValidationMessages.Publication.IsRequiredMessage)
            .WithOptions(options);
        
        if (campaign is not null)
        {
            var publication = Campaign.PublicationCodes
                .Single(code => code.Value == campaign.Publication);
            
            modeRequirement.WithValue(_campaignAggregateConverter.From(publication));
        }
        
        return modeRequirement;
    }
}