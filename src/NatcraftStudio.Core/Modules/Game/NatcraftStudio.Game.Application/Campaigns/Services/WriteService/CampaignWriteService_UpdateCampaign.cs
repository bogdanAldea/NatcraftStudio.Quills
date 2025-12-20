using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services.WriteService;

public partial class CampaignWriteService
{
    public async Task<Result<Guid>> UpdateCampaignAsync(Guid campaignIdGuid, CampaignAddEditRequest addEditRequest, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _userSessionService.GetLogInIdentity();
            var campaignId = new CampaignId(campaignIdGuid);
            
            await _aggregateValidator.ValidateCampaignId(campaignId);
            await _aggregateValidator.ValidateCampaignRequest(addEditRequest.Campaign);
            
            var campaignToBeUpdated = await GetCampaignById(campaignId, cancellationToken);

            if (campaignToBeUpdated is null)
                return HandleNotFoundFailure<Guid>($"Campaign with id {campaignIdGuid} not found.");
                
            string? newUrl = null;

            if (addEditRequest.Campaign.PictureFile is not null)
            {
                var blob = await _fileStorageService.PrepareBlob(addEditRequest.Campaign.PictureFile, cancellationToken);
                newUrl = blob.Url;
            }

            var buildModel = new CampaignBuildModel
            {
                CreatorId = userId,
                Title = addEditRequest.Campaign.Title,
                Synopsis = addEditRequest.Campaign.Synopsis,
                Tags = addEditRequest.Campaign.Tags,
                Mode = (ModeCode)addEditRequest.Campaign.Mode,
                Publication = (PublicationCode)addEditRequest.Campaign.Publication,
                PictureUrl  = newUrl ?? campaignToBeUpdated.PictureUrl,
            };

            var campaign = campaignToBeUpdated.Update(buildModel);
            _campaignAggregateRepository.UpdateCampaign(campaign);

            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            
            return HandleSuccess(campaignIdGuid, "Campaign updated successfully.");
        }
        catch (DomainInvariantException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}