using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Entities;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Repositories;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Campaign.Domain.Players.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignHandler : IBaseCommandHandler<CreateCampaignCommand, Guid>
{
    private readonly IUserSessionService _userSessionService;
    private readonly ICampaignRepository _repository;
    private readonly IPlayerRepository _playerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly BaseProgressCacheService<CreationStepCode, CampaignProgressModel> _cacheService;

    public CreateCampaignHandler(
        ICampaignRepository repository, 
        IPlayerRepository playerRepository,
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cacheService, 
        IUnitOfWork unitOfWork, 
        IUserSessionService userSessionService)
    {
        _repository = repository;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
        _userSessionService = userSessionService;
        _playerRepository = playerRepository;
    }

    public async Task<Result<Guid>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await GetCampaignProgressModel();
        
        if (progress is null)
            return HandleCampaignProgressNotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var campaign = CreateCampaign(progress, cancellationToken);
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
        return await _cacheService.GetAsync();
    }
    
    private Result<Guid> HandleCampaignProgressNotFound()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Progress could not be found."));
    }
    
    private Domain.Campaigns.Entities.Campaign CreateCampaign(CampaignProgressModel progressModel, CancellationToken cancellationToken)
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
        
        var campaign = Domain.Campaigns.Entities.Campaign.Create(buildModel);

        _repository.CreateCampaign(campaign);
        
        return campaign;
    }

    private Member AddUserAsMember(Domain.Campaigns.Entities.Campaign campaign)
    {
        var userEmail = _userSessionService.GetEmail();
        Member member = campaign.AddGameMasterMemberAsync(userEmail);
        
        return member;
    }

    private void CreatePlayerProfile(CampaignId campaignId, MemberId memberId)
    {
        var player = Player.CreateAsync(campaignId, memberId);
        _playerRepository.CreatePlayer(player);
    }
}