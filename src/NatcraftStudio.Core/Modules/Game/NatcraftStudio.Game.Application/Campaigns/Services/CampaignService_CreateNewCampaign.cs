using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Application.Campaigns.Validators;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> CreateNewCampaignAsync(CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();
        
        await new CampaignProgressModelValidator()
            .ValidateAsync(progress, cancellationToken);
        
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var campaign = CreateCampaign(progress);
            var member = AddUserAsMember(campaign, progress.MemberRoleCode);
            CreatePlayerProfile(campaign.Id, member.Id);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            await _progressCacheService.ClearAsync();
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                campaign.Id.Value, "Campaign Created Successfully"));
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
    
    private Member AddUserAsMember(Campaign campaign, EnumVerbose<MemberRoleCode> memberRoleCode)
    {
        var userEmail = _userSessionService.GetEmail();
        var userIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity());

        var memberBuildModel = new MemberBuildModel
        {
            CampaignId = campaign.Id,
            UserIdentityId = userIdentityId,
            MemberRoleCode = memberRoleCode.Value,
            EmailAddress = userEmail
        };
        
        Member member = campaign.AddGameMasterMemberAsync(memberBuildModel);
        
        return member;
    }
    
    private void CreatePlayerProfile(CampaignId campaignId, MemberId memberId)
    {
        var userIdentityId = _userSessionService.GetLogInIdentity();
        
        var player = Player.CreateAsync(campaignId, memberId, new UserIdentityId(userIdentityId));
        _playerRepository.CreatePlayer(player);
    }
}