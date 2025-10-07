using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Invites.SendInviteForCampaign;

public class SendInviteForCampaignCommand : IBaseCommand<Guid>
{
    public required CampaignId CampaignId { get; init; }

    public required string InvitedPersonEmail { get; init; }
}