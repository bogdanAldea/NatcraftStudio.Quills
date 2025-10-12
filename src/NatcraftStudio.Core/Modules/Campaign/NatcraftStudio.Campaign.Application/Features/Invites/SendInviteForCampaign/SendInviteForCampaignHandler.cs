using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Invites.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Invites.SendInviteForCampaign;

public class SendInviteForCampaignHandler : IBaseCommandHandler<SendInviteForCampaignCommand, Guid>
{
    private readonly IInviteRepository _inviteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SendInviteForCampaignHandler(
        IInviteRepository inviteRepository, 
        IUnitOfWork unitOfWork)
    {
        _inviteRepository = inviteRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<Result<Guid>> Handle(SendInviteForCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var model = new InviteBuildModel
            { CampaignId = request.CampaignId, 
                InvitedPersonEmail = request.InvitedPersonEmail 
            };
            
            Invite newInvite = await Invite.CreateAsync(model, cancellationToken);
            
            await _inviteRepository.CreateInviteAsync(newInvite, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(newInvite.Id.Value);
        }
        catch (DomainException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
    }
}