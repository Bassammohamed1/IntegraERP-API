using ApplicationLayer.Interfaces.Features;
using DomainLayer.Models;
using InfrastructureLayer.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace InfrastructureLayer.SignalR
{
    public class SignalRNotificationSender(IHubContext<ChatHub> hubContext) : INotificationSender
    {
        private readonly IHubContext<ChatHub> _hubContext = hubContext;

        public async Task SendToUsers(IEnumerable<string> userIDs, Notification notification)
        {
            await _hubContext.Clients.Users(userIDs)
            .SendAsync("ReceiveNotification", notification);
        }
    }
}
