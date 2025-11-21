using Microsoft.AspNetCore.SignalR;
using NatcraftStudio.Game.Contracts.__Common;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Endpoints.__Common;

public class InviteNotificationPublisher : IInviteNotificationPublisher
{
    private readonly IHubContext<NotificationsHub> _hubContext;

    public InviteNotificationPublisher(IHubContext<NotificationsHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyInviteSentAsync(SentInviteResponse notification, CancellationToken cancellationToken)
    {
        await _hubContext.Clients
            .Group($"email:{notification.EmailAddress}")
            .SendAsync("inviteSent", notification, cancellationToken);
    }
}