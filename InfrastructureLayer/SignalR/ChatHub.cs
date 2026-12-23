using ApplicationLayer.Interfaces.Services;
using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace InfrastructureLayer.Hubs
{
    public class ChatHub(IUnitOfWork unitOfWork, INotificationsService notificationsService) : Hub
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INotificationsService _notificationsService = notificationsService;

        public override async Task OnConnectedAsync()
        {
            var userID = Context.UserIdentifier;
            var connectionID = Context.ConnectionId;

            var addedUserConnecction = await _unitOfWork.UserConnections.Add(new UserConnection { UserID = userID, ConnectionID = connectionID });
            var result = await _unitOfWork.Commit();

            if (addedUserConnecction is null || result <= 0)
                throw new InvalidOperationException("Something went wrong while adding userConnection in db.");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var existingConnection = await _unitOfWork.UserConnections.GetByPredicate(uc => uc.ConnectionID == Context.ConnectionId);

            if (existingConnection is not null)
            {
                var deletedUserConnection = _unitOfWork.UserConnections.Delete(existingConnection);

                var result = await _unitOfWork.Commit();

                if (deletedUserConnection is null || result <= 0)
                    throw new InvalidOperationException("Something went wrong while deleting userConnection from db.");
            }
            else
                throw new Exception($"No existing connection with id: {Context.ConnectionId}.");

            await base.OnDisconnectedAsync(exception);
        }

        public async Task MarkNotificationAsRead(int notificationID)
        {
            var result = await _notificationsService.MarkNotificationAsRead(notificationID);

            if (result.Succeeded)
                await Clients.Caller.SendAsync("NotificationMarkedAsRead");
            else
                throw new Exception(result.Error);
        }

        public async Task MarkUnreadedNotificationAsRead()
        {
            var result = await _notificationsService.MarkUnreadedNotificationsAsRead();

            if (result.Succeeded)
                await Clients.Caller.SendAsync("UnreadedNotificationsMarkedAsRead");
            else
                throw new Exception(result.Error);
        }
    }
}
