using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NatcraftStudio.Game.Endpoints.__Common;

public class NotificationsHub : Hub
{
    public async Task SubscribeToEmail(string email)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"email:{email}");
            Console.WriteLine($"[SignalR] Connection {Context.ConnectionId} joined group email:{email}");
        }
    }
}