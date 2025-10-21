using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> UpdateCampaignAsync(
        Guid campaignIdGuid, 
        CampaignRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
            
            await _aggregateValidator.ValidateCampaignId(campaignId);
            await _aggregateValidator.ValidateCampaignRequest(request);
            
            var campaignToBeUpdated = await GetCampaignById(campaignId, cancellationToken);

            if (campaignToBeUpdated is null)
                return HandleCampaignNotFoundFailure<Guid>(campaignId);

            var pictureUrl = await GetPictureUrl(request, cancellationToken);

            var buildModel = new CampaignBuildModel
            {
                Title = request.Title,
                Synopsis = request.Synopsis,
                Tags = request.Tags,
                Mode = _campaignConverter.FromMode(request.Mode).Value,
                Publication = _campaignConverter.FromPublication(request.Publication).Value,
                PictureUrl = pictureUrl,
            };

            var campaign = campaignToBeUpdated.Update(buildModel);
            _campaignRepository.UpdateCampaign(campaign);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(campaign.Id.Value, "Campaign updated successfully."));
        }
        catch (DomainValidationException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }

    private async Task<string> GetPictureUrl(CampaignRequest request, CancellationToken cancellationToken)
    {
        if (request.PictureFile is not null && string.IsNullOrEmpty(request.PictureUrl))
        {
            var blob = await _fileStorageService.PrepareBlob(request.PictureFile, cancellationToken);
            return blob.Url;
        }
        
        return request.PictureUrl;
    }
}