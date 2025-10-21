using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Application.Campaigns.Validators;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> EditCampaignAsync(
        Guid campaignIdGuid,
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);

        await _aggregateValidator.ValidateCampaignId(campaignId);
        
        Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

        if (campaign is null)
            return HandleCampaignNotFoundFailure<Guid>(campaignIdGuid);
        
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();
        
        await _aggregateValidator.ValidateCampaignProgress(progress);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            Campaign modifiedCampaign = UpdateCampaign(campaign, progress);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            await _progressCacheService.ClearAsync();
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                modifiedCampaign.Id.Value, "Campaign updated successfully"));
        }
        catch (DomainValidationException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }

    private async Task<Campaign?> GetCampaignById(CampaignId campaignId, CancellationToken cancellationToken)
    {
        var campaign = await _context.Campaigns
            .SingleOrDefaultAsync(campaign => campaign.Id == campaignId, cancellationToken);
            
        return campaign;
    }
    
    private Result<T> HandleCampaignNotFoundFailure<T>(Guid campaignId)
    {
        return Result<T>.Failure(Error.NotFoundError($"Campaign with id {campaignId} not found."));
    }

    private Campaign UpdateCampaign(Campaign campaignToBeModified, CampaignProgressModel progressModel)
    {
        var buildModel = new CampaignBuildModel
        {
            Title = progressModel.Title!,
            Synopsis = progressModel.Synopsys,
            PictureUrl = progressModel.Picture!.Url,
            Tags = progressModel.Tags!,
            Mode = progressModel.Mode!.Value,
            Publication = progressModel.Publication!.Value,
        };
        
        var campaignModified = campaignToBeModified.Update(buildModel);

        _campaignRepository.UpdateCampaign(campaignModified);
        
        return campaignModified;
    }
}