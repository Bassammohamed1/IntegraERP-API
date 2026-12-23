using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Features;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System.Linq.Expressions;

namespace ApplicationLayer.Services
{
    public class NotificationsService(IUnitOfWork unitOfWork, INotificationSender notificationSender, IUsersService usersService) : INotificationsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INotificationSender _notificationSender = notificationSender;
        private readonly IUsersService _usersService = usersService;

        public async Task<IEnumerable<Notification>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.Notifications.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> CreateNotification(int? rawMaterialID, int? productID, int notificationType)
        {
            if (notificationType == 1 || notificationType == 2)
            {
                if (rawMaterialID.HasValue)
                {
                    var existingRawMaterial = await _unitOfWork.RawMaterials.Get(rawMaterialID ?? 0);

                    if (existingRawMaterial is null)
                        return new ProcessResult { Succeeded = false, Error = $"No raw material exist with id:{rawMaterialID}." };

                    var existingRawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(s => s.RawMaterialID == rawMaterialID);

                    if (existingRawMaterialStock is null)
                        return new ProcessResult { Succeeded = false, Error = $"No avaliable stock for raw material with id:{rawMaterialID}." };

                    if (notificationType == 1)
                    {
                        if (existingRawMaterial.MinimumStockLevel < existingRawMaterialStock.AvailableQuantity)
                            return new ProcessResult { Succeeded = false, Error = $"Raw material with id:{rawMaterialID} hasn't reached it's minimum stock level." };
                    }
                    else
                    {
                        if (existingRawMaterialStock.AvailableQuantity > 0)
                            return new ProcessResult { Succeeded = false, Error = $"Raw material with id:{rawMaterialID} isn't out of stock." };
                    }

                    var existingNotifications = await _unitOfWork.Notifications.GetAllByPredicate(n => n.RawMaterialID == rawMaterialID);

                    if (existingNotifications.Any())
                    {
                        var filteredNotifications = existingNotifications.Where(n => !n.IsRead
                        && n.Date > DateTime.Now.AddDays(-2)
                        && n.RawMaterialID == rawMaterialID);

                        if (!filteredNotifications.Any())
                        {
                            var notification = new Notification
                            {
                                Title = notificationType == 1 ? $"Raw material with id: {rawMaterialID} reached minimum stock level"
                                : $"Raw material with id: {rawMaterialID} is out of stock",
                                Description = notificationType == 1 ? $"Raw material with id: {rawMaterialID} has reached it's minimum stock level current stock: {existingRawMaterialStock.AvailableQuantity}"
                                : $"Raw material with id: {rawMaterialID} is out of stock current stock: {existingRawMaterialStock.AvailableQuantity}",
                                Date = DateTime.Now,
                                RawMaterialID = rawMaterialID
                            };

                            var addedNotification = await _unitOfWork.Notifications.Add(notification);

                            if (addedNotification is null)
                                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding notification." };

                            var activeIDs = new List<string>();
                            var allIDs = new List<string>();

                            var adminID = await _usersService.GetAdmin();
                            var warehouseManagersIDs = await _usersService.GetWarehouseManagers();

                            allIDs.Add(adminID);
                            allIDs.AddRange(warehouseManagersIDs);

                            foreach (var id in allIDs)
                            {
                                var user = await _unitOfWork.UserConnections.GetByPredicate(uc => uc.UserID == id);

                                if (user is not null)
                                    activeIDs.Add(id);
                            }

                            await _notificationSender.SendToUsers(activeIDs, addedNotification);
                        }
                        else
                            return new ProcessResult { Succeeded = true };
                    }
                    else
                    {
                        var notification = new Notification
                        {
                            Title = notificationType == 1 ? $"Raw material with id: {rawMaterialID} reached minimum stock level"
                            : $"Raw material with id: {rawMaterialID} is out of stock",
                            Description = notificationType == 1 ? $"Raw material with id: {rawMaterialID} has reached it's minimum stock level current stock: {existingRawMaterialStock.AvailableQuantity}"
                            : $"Raw material with id: {rawMaterialID} is out of stock current stock: {existingRawMaterialStock.AvailableQuantity}",
                            Date = DateTime.Now,
                            RawMaterialID = rawMaterialID
                        };

                        var addedNotification = await _unitOfWork.Notifications.Add(notification);

                        if (addedNotification is null)
                            return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding notification." };

                        var activeIDs = new List<string>();
                        var allIDs = new List<string>();

                        var adminID = await _usersService.GetAdmin();
                        var warehouseManagersIDs = await _usersService.GetWarehouseManagers();

                        allIDs.Add(adminID);
                        allIDs.AddRange(warehouseManagersIDs);

                        foreach (var id in allIDs)
                        {
                            var user = await _unitOfWork.UserConnections.GetByPredicate(uc => uc.UserID == id);

                            if (user is not null)
                                activeIDs.Add(id);
                        }

                        await _notificationSender.SendToUsers(activeIDs, addedNotification);
                    }

                    var result = await _unitOfWork.Commit();

                    return result > 0 ? new ProcessResult { Succeeded = true }
                    : new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation in db." };

                }
                else if (productID.HasValue)
                {
                    if (notificationType != 2)
                        return new ProcessResult { Succeeded = false, Error = "Invalid notification type for products." };

                    var existingProduct = await _unitOfWork.Products.Get(productID ?? 0);

                    if (existingProduct is null)
                        return new ProcessResult { Succeeded = false, Error = $"No product exist with id:{productID}." };

                    var existingProductStock = await _unitOfWork.Stocks.GetByPredicate(s => s.ProductID == productID);

                    if (existingProductStock is null)
                        return new ProcessResult { Succeeded = false, Error = $"No avaliable stock for product with id:{rawMaterialID}." };

                    if (existingProductStock.AvailableQuantity > 0)
                        return new ProcessResult { Succeeded = false, Error = $"Product with id:{productID} isn't out of stock." };

                    var existingNotifications = await _unitOfWork.Notifications.GetAllByPredicate(n => n.ProductID == productID);

                    if (existingNotifications.Any())
                    {
                        var filteredNotifications = existingNotifications.Where(n => !n.IsRead
                        && n.Date > DateTime.Now.AddDays(-2)
                        && n.ProductID == productID);

                        if (!filteredNotifications.Any())
                        {
                            var notification = new Notification
                            {
                                Title = $"Product with id: {productID} is out of stock",
                                Description = $"Product with id: {productID} is out of stock current stock: {existingProductStock.AvailableQuantity}",
                                Date = DateTime.Now,
                                ProductID = productID
                            };

                            var addedNotification = await _unitOfWork.Notifications.Add(notification);

                            if (addedNotification is null)
                                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding notification." };

                            var activeIDs = new List<string>();
                            var allIDs = new List<string>();

                            var adminID = await _usersService.GetAdmin();
                            var warehouseManagersIDs = await _usersService.GetWarehouseManagers();

                            allIDs.Add(adminID);
                            allIDs.AddRange(warehouseManagersIDs);

                            foreach (var id in allIDs)
                            {
                                var user = await _unitOfWork.UserConnections.GetByPredicate(uc => uc.UserID == id);

                                if (user is not null)
                                    activeIDs.Add(id);
                            }

                            await _notificationSender.SendToUsers(activeIDs, addedNotification);
                        }
                        else
                            return new ProcessResult { Succeeded = true };
                    }
                    else
                    {
                        var notification = new Notification
                        {
                            Title = $"Product with id: {rawMaterialID} is out of stock",
                            Description = $"Product with id: {productID} is out of stock current stock: {existingProductStock.AvailableQuantity}",
                            Date = DateTime.Now,
                            ProductID = productID
                        };

                        var addedNotification = await _unitOfWork.Notifications.Add(notification);

                        if (addedNotification is null)
                            return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding notification." };

                        var activeIDs = new List<string>();
                        var allIDs = new List<string>();

                        var adminID = await _usersService.GetAdmin();
                        var warehouseManagersIDs = await _usersService.GetWarehouseManagers();

                        allIDs.Add(adminID);
                        allIDs.AddRange(warehouseManagersIDs);

                        foreach (var id in allIDs)
                        {
                            var user = await _unitOfWork.UserConnections.GetByPredicate(uc => uc.UserID == id);

                            if (user is not null)
                                activeIDs.Add(id);
                        }

                        await _notificationSender.SendToUsers(activeIDs, addedNotification);
                    }

                    var result = await _unitOfWork.Commit();

                    return result > 0 ? new ProcessResult { Succeeded = true }
                    : new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation in db." };
                }

                return new ProcessResult { Succeeded = false, Error = "Raw material id and product id both can't be null." };
            }

            return new ProcessResult { Succeeded = false, Error = "Notification type must equal either 1 or 2." };
        }

        public async Task<Notification> GetNotification(int notificationID)
        {
            return await _unitOfWork.Notifications.Get(notificationID);
        }

        public async Task<ProcessResult> GetNotifications()
        {
            var notifications = await _unitOfWork.Notifications.GetAll();

            return new ProcessResult
            {
                Succeeded = true,
                Model = new
                {
                    ReadedNotifications = notifications.Where(n => n.IsRead),
                    UnreadedNotifications = notifications.Where(n => !n.IsRead)
                }
            };
        }

        public async Task<ProcessResult> MarkNotificationAsRead(int notificationID)
        {
            var existingNotification = await _unitOfWork.Notifications.Get(notificationID);

            if (existingNotification is null)
                return new ProcessResult { Succeeded = false, Error = $"No notification exist with id: {notificationID}." };

            existingNotification.IsRead = true;

            var result = await _unitOfWork.Commit();

            return result > 0 ? new ProcessResult { Succeeded = true }
            : new ProcessResult
            {
                Succeeded = false,
                Error = "Something went wrong while saving the operation in db."
            };
        }

        public async Task<ProcessResult> MarkUnreadedNotificationsAsRead()
        {
            var existingNotifications = await _unitOfWork.Notifications.GetAllByPredicate(n => !n.IsRead);

            if (!existingNotifications.Any())
                return new ProcessResult { Succeeded = false, Error = "No notifications exist." };

            foreach (var notification in existingNotifications)
            {
                notification.IsRead = true;
            }

            var result = await _unitOfWork.Commit();

            return result > 0 ? new ProcessResult { Succeeded = true }
            : new ProcessResult
            {
                Succeeded = false,
                Error = "Something went wrong while saving the operation in db."
            };
        }
    }
}
