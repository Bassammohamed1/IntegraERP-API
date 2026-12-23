
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Features;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using FakeItEasy;
using Xunit;
using System.Linq.Expressions;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class NotificationsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationSender _notificationSender;
        private readonly IUsersService _usersService;
        private readonly NotificationsService _service;

        public NotificationsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _notificationSender = A.Fake<INotificationSender>();
            _usersService = A.Fake<IUsersService>();

            _service = new NotificationsService(
                _unitOfWork,
                _notificationSender,
                _usersService);
        }

        // ---------------- GET ALL ----------------

        [Fact]
        public async Task GetAll_ReturnsNotifications()
        {
            var notifications = new List<Notification>
            {
                new() { ID = 1, Title = "Low stock" },
                new() { ID = 2, Title = "Out of stock" }
            };

            A.CallTo(() => _unitOfWork.Notifications.GetAll(
                    1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Notification>>(notifications));

            var result = await _service.GetAll(1, 10, null, null, null);

            Assert.Equal(2, result.Count());
        }

        // ---------------- CREATE NOTIFICATION ----------------

        [Fact]
        public async Task CreateNotification_WhenNotificationTypeIsInvalid_ReturnsFailure()
        {
            var result = await _service.CreateNotification(1, null, 3);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Notification type must equal either 1 or 2.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenBothIDsAreNull_ReturnsFailure()
        {
            var result = await _service.CreateNotification(null, null, 1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Raw material id and product id both can't be null.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenRawMaterialDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.CreateNotification(1, null, 1);

            Assert.False(result.Succeeded);
            Assert.Equal("No raw material exist with id:1.", result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenRawMaterialStockIsAboveMinimum_ReturnsFailure()
        {
            SetupRawMaterialScenario(
                minimumStockLevel: 5,
                stockQuantity: 10);

            var result = await _service.CreateNotification(1, null, 1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Raw material with id:1 hasn't reached it's minimum stock level.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenRawMaterialIsNotOutOfStock_ReturnsFailure()
        {
            SetupRawMaterialScenario(
                            minimumStockLevel: 10,
                            stockQuantity: 5);
            var result = await _service.CreateNotification(1, null, 2);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Raw material with id:1 isn't out of stock.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenAddingRawMaterialNotificationFails_ReturnsFailure()
        {
            SetupRawMaterialScenario(
                minimumStockLevel: 10,
                stockQuantity: 5);

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(
                    new List<Notification>()));

            A.CallTo(() => _unitOfWork.Notifications.Add(
                    A<Notification>._))
                .Returns(Task.FromResult<Notification>(null!));

            var result = await _service.CreateNotification(1, null, 1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding notification.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenUnreadNotificationAlreadyExists_ReturnsSuccessWithoutAddingAnother()
        {
            SetupRawMaterialScenario(
                minimumStockLevel: 10,
                stockQuantity: 5);

            var existingNotification = new Notification
            {
                ID = 1,
                RawMaterialID = 1,
                IsRead = false,
                Date = DateTime.Now
            };

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(
                    new List<Notification> { existingNotification }));

            var result = await _service.CreateNotification(1, null, 1);

            Assert.True(result.Succeeded);

            A.CallTo(() => _unitOfWork.Notifications.Add(
                    A<Notification>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task CreateNotification_WhenProductNotificationTypeIsNotTwo_ReturnsFailure()
        {
            var result = await _service.CreateNotification(null, 1, 1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Invalid notification type for products.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenProductDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.CreateNotification(null, 1, 2);

            Assert.False(result.Succeeded);
            Assert.Equal("No product exist with id:1.", result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenProductStockIsAboveZero_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 1,
                    Quantity = 10,
                    ReservedQuantity = 0
                }));

            var result = await _service.CreateNotification(null, 1, 2);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Product with id:1 isn't out of stock.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenAddingProductNotificationFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 1,
                    Quantity = 0,
                    ReservedQuantity = 0
                }));

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(
                    new List<Notification>()));

            A.CallTo(() => _unitOfWork.Notifications.Add(
                    A<Notification>._))
                .Returns(Task.FromResult<Notification>(null!));

            var result = await _service.CreateNotification(null, 1, 2);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding notification.",
                result.Error);
        }

        [Fact]
        public async Task CreateNotification_WhenProductUnreadNotificationAlreadyExists_ReturnsSuccessWithoutAddingAnother()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 1,
                    Quantity = 0,
                    ReservedQuantity = 0
                }));

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(
                    new List<Notification>
                    {
                        new()
                        {
                            ProductID = 1,
                            IsRead = false,
                            Date = DateTime.Now
                        }
                    }));

            var result = await _service.CreateNotification(null, 1, 2);

            Assert.True(result.Succeeded);

            A.CallTo(() => _unitOfWork.Notifications.Add(
                    A<Notification>._))
                .MustNotHaveHappened();
        }

        // ---------------- GET NOTIFICATION ----------------

        [Fact]
        public async Task GetNotification_ReturnsNotification()
        {
            var notification = new Notification
            {
                ID = 1,
                Title = "Low stock"
            };

            A.CallTo(() => _unitOfWork.Notifications.Get(1))
                .Returns(Task.FromResult(notification));

            var result = await _service.GetNotification(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.ID);
        }

        // ---------------- GET NOTIFICATIONS ----------------

        [Fact]
        public async Task GetNotifications_ReturnsReadAndUnreadNotifications()
        {
            var notifications = new List<Notification>
            {
                new() { ID = 1, IsRead = true },
                new() { ID = 2, IsRead = false },
                new() { ID = 3, IsRead = false }
            };

            A.CallTo(() => _unitOfWork.Notifications.GetAll())
                .Returns(Task.FromResult<IEnumerable<Notification>>(notifications));

            var result = await _service.GetNotifications();

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);

            var readNotifications = (IEnumerable<Notification>)
                result.Model!.GetType()
                    .GetProperty("ReadedNotifications")!
                    .GetValue(result.Model)!;

            var unreadNotifications = (IEnumerable<Notification>)
                result.Model.GetType()
                    .GetProperty("UnreadedNotifications")!
                    .GetValue(result.Model)!;

            Assert.Single(readNotifications);
            Assert.Equal(2, unreadNotifications.Count());
        }

        // ---------------- MARK AS READ ----------------

        [Fact]
        public async Task MarkNotificationAsRead_WhenNotificationDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Notifications.Get(1))
                .Returns(Task.FromResult<Notification>(null!));

            var result = await _service.MarkNotificationAsRead(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No notification exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task MarkNotificationAsRead_WithExistingNotification_MarksItAsRead()
        {
            var notification = new Notification
            {
                ID = 1,
                IsRead = false
            };

            A.CallTo(() => _unitOfWork.Notifications.Get(1))
                .Returns(Task.FromResult(notification));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.MarkNotificationAsRead(1);

            Assert.True(result.Succeeded);
            Assert.True(notification.IsRead);
        }

        [Fact]
        public async Task MarkNotificationAsRead_WhenCommitFails_ReturnsFailure()
        {
            var notification = new Notification
            {
                ID = 1,
                IsRead = false
            };

            A.CallTo(() => _unitOfWork.Notifications.Get(1))
                .Returns(Task.FromResult(notification));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.MarkNotificationAsRead(1);

            Assert.False(result.Succeeded);
            Assert.True(notification.IsRead);
            Assert.Equal(
                "Something went wrong while saving the operation in db.",
                result.Error);
        }

        // ---------------- MARK ALL AS READ ----------------

        [Fact]
        public async Task MarkUnreadedNotificationsAsRead_WhenNotificationsExistAndCommitFails_ReturnsFailure()
        {
            var notifications = new List<Notification>
            {
                new() { ID = 1, IsRead = false },
                new() { ID = 2, IsRead = false }
            };

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(notifications));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.MarkUnreadedNotificationsAsRead();

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task MarkUnreadedNotificationsAsRead_WhenNoNotificationsExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(
                    new List<Notification>()));

            var result = await _service.MarkUnreadedNotificationsAsRead();

            Assert.False(result.Succeeded);
            Assert.Equal(
             "No notifications exist.",
             result.Error);
        }

        [Fact]
        public async Task MarkUnreadedNotificationsAsRead_WhenNotificationsExist_ReturnsSuccess()
        {
            var notifications = new List<Notification>
            {
                new() { ID = 1, IsRead = false },
                new() { ID = 2, IsRead = false }
            };

            A.CallTo(() => _unitOfWork.Notifications.GetAllByPredicate(
                    A<Expression<Func<Notification, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Notification>>(notifications));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.MarkUnreadedNotificationsAsRead();

            Assert.True(result.Succeeded);
        }

        // ---------------- HELPERS ----------------

        private void SetupRawMaterialScenario(
            int minimumStockLevel,
            int stockQuantity)
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(new RawMaterial
                {
                    ID = 1,
                    MinimumStockLevel = minimumStockLevel
                }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    RawMaterialID = 1,
                    Quantity = stockQuantity,
                    ReservedQuantity = 0
                }));
        }
    }
}
