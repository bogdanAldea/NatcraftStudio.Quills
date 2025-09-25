using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Domain.BuildModel.Invites;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Invitation_SendCampaignInvitation;

public record SendCampaignInvitationCommand : IBaseCommand<Guid>, IInviteBuildModel
{
    [Required]
    public CampaignId CampaignId { get; init; }
    
    [Required]
    [EmailAddress]
    public string SendToEmail { get; init; } = null!;
}