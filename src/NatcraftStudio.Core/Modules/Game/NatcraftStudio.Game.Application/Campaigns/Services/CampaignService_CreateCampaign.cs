using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> CreateCampaignAsync(
        CampaignRequest request, 
        CancellationToken cancellationToken)
    {
        await _gameUnitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            await _aggregateValidator.ValidateCampaignRequest(request);
            
            var blob = await _fileStorageService.PrepareBlob(request.PictureFile!, cancellationToken);

            var buildModel = new CampaignBuildModel
            {
                Title = request.Title,
                Synopsis = request.Synopsis,
                Tags = request.Tags,
                Mode = (ModeCode)request.Mode,
                Publication = (PublicationCode)request.Publication,
                PictureUrl = blob.Url
            };

            var campaign = Campaign.Create(buildModel);

            if (buildModel.Mode == ModeCode.CampaignMode)
            {
                var memberBuildModel = new MemberBuildModel
                {
                    CampaignId = campaign.Id,
                    EmailAddress = _userSessionService.GetEmail(),
                    MemberRoleCode = MemberRoleCode.GameMaster,
                    UserIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity())
                };
                
                var member = campaign.AddGameMasterMemberAsync(memberBuildModel);
                
                var player = Player.Create(
                    campaign.Id,
                    member.Id,
                    member.UserIdentityId
                );

                _playerAggregateRepository.CreatePlayer(player);
            }
            
            if (buildModel.Mode != ModeCode.CampaignMode)
            {
                var memberBuildModel = new MemberBuildModel
                {
                    CampaignId = campaign.Id,
                    EmailAddress = _userSessionService.GetEmail(),
                    MemberRoleCode = MemberRoleCode.Player,
                    UserIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity())
                };
                
                var member = campaign.AddPlayerMemberAsync(memberBuildModel);

                var player = Player.Create(
                    campaign.Id,
                    member.Id,
                    member.UserIdentityId
                );
                
                _playerAggregateRepository.CreatePlayer(player);
            }
            
            _campaignAggregateRepository.CreateCampaign(campaign);

            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            await _gameUnitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(campaign.Id.Value, "Campaign created successfully.");
        }
        catch (DomainInvariantException exception)
        {
            await _gameUnitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            await _gameUnitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}