using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Contracts.__Common;

public interface IInviteNotificationPublisher
{
    Task NotifyInviteSentAsync(
        SentInviteResponse notification, 
        CancellationToken cancellationToken);
}