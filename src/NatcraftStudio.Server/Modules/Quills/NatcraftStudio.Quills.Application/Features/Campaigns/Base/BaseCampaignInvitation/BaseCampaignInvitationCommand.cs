using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Domain.Enums.Invites;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignInvitation;

public record BaseCampaignInvitationCommand : IBaseCommand<Guid>
{
    [Required]
    public CampaignId CampaignId { get; init; }
    
    [Required]
    public InviteId InviteId { get; init; }
    
    [Required]
    public InviteStatusCode StatusCode { get; init; }
}