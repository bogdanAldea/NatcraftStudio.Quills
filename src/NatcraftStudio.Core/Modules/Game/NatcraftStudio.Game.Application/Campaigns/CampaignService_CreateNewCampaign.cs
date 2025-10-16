using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.Campaigns;

public partial class CampaignService
{
    public async Task<Result<Guid>> CreateNewCampaign(CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();
        
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var campaign = CreateCampaign(progress);
            var member = AddUserAsMember(campaign);
            CreatePlayerProfile(campaign.Id, member.Id);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(campaign.Id.Value);
        }
        catch (DomainException exception)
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
    
    private async Task<CampaignProgressModel?> GetCampaignProgressModel()
    {
        var progress = new CampaignProgressModel
        {
            SessionId = string.Empty,
            ValidatingStep = CampaignCreationStepCode.None,
            NextStep = CampaignCreationStepCode.None,
            CompletedSteps = Campaign.CreationStepCodes.Select(x => new EnumVerbose<CampaignCreationStepCode>()
            {
                Name = x.Name,
                Value = x.Value,
            }).ToList(),
            RequiredSteps = Campaign.CreationStepCodes.ToList(),
            IsComplete = true,
            Title = "Lord of the Rings",
            Picture = new BlobResult
            {
                ContentType = "image/jpeg",
                Path = "urlPath",
                SizeBytes = 100,
                Url = "url"
            },
            Mode = Campaign.ModeCodes[0],
            Publication = Campaign.PublicationCodes[1]
        };
        
        return await Task.FromResult(progress);
    }
    
    private Result<Guid> HandleCampaignProgressNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Progress could not be found."));
    }
    
    private Campaign CreateCampaign(CampaignProgressModel progressModel)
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
        
        var campaign = Campaign.Create(buildModel);

        _campaignRepository.CreateCampaign(campaign);
        
        return campaign;
    }
    
    private Member AddUserAsMember(Campaign campaign)
    {
        var userEmail = _userSessionService.GetEmail();
        var userIdentityId = _userSessionService.GetLogInIdentity();
        
        Member member = campaign.AddGameMasterMemberAsync(userEmail, new UserIdentityId(userIdentityId));
        
        return member;
    }
    
    private void CreatePlayerProfile(CampaignId campaignId, MemberId memberId)
    {
        var userIdentityId = _userSessionService.GetLogInIdentity();
        
        var player = Player.CreateAsync(campaignId, memberId, new UserIdentityId(userIdentityId));
        _playerRepository.CreatePlayer(player);
    }
}