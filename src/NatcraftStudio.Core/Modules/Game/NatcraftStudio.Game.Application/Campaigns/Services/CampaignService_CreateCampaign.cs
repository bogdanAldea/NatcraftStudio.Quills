using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> CreateCampaignAsync(
        CampaignRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            await _aggregateValidator.ValidateCampaignRequest(request);
            
            var blob = await _fileStorageService.PrepareBlob(request.PictureFile!, cancellationToken);

            var buildModel = new CampaignBuildModel
            {
                Title = request.Title,
                Synopsis = request.Synopsis,
                Tags = request.Tags,
                Mode = _campaignConverter.FromMode(request.Mode).Value,
                Publication = _campaignConverter.FromPublication(request.Publication).Value,
                PictureUrl = blob.Url
            };

            var campaign = Campaign.Create(buildModel);
            _campaignRepository.CreateCampaign(campaign);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(campaign.Id.Value, "Campaign created successfully."));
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
}