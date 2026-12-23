using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class SalesOrdersServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsersService _usersService;
        private readonly SalesOrdersService _service;

        public SalesOrdersServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _usersService = A.Fake<IUsersService>();

            A.CallTo(() => _usersService.CurrentUserID)
                .Returns("customer-1");

            _service = new SalesOrdersService(
                _unitOfWork,
                _usersService,
                A.Fake<ILogger<SalesOrdersService>>());
        }

        [Fact]
        public async Task GetAll_ReturnsSalesOrders()
        {
            var orders = new List<SalesOrder>
            {
                new() { ID = 1 },
                new() { ID = 2 }
            };

            A.CallTo(() => _unitOfWork.SalesOrders.GetAll(
                0, 0, null, null, null))
                .Returns(orders);

            var result = await _service.GetAll(0, 0, null, null, null);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task CreateSalesOrder_ProductDoesNotExist_ReturnsFailure()
        {
            var data = new CreateSalesOrderDTO { ProductID = 1 };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns((Product)null!);

            var result = await _service.CreateSalesOrder(data);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreateSalesOrder_QuantityExceedsAvailableStock_ReturnsFailure()
        {
            var data = new CreateSalesOrderDTO
            {
                ProductID = 1,
                Quantity = 20
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(new Product { ID = 1, SellingPrice = 100 });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(new Stock { ProductID = 1, Quantity = 5 });

            var result = await _service.CreateSalesOrder(data);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreateSalesOrder_NoExistingOpenOrder_CreatesNewOrder()
        {
            var data = new CreateSalesOrderDTO
            {
                ProductID = 1,
                Quantity = 2,
                Discount = 0,
                Tax = 10,
                ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7))
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(new Product { ID = 1, SellingPrice = 100 });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(new Stock { ProductID = 1, Quantity = 10 });

            A.CallTo(() => _unitOfWork.SalesOrders.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesOrder, bool>>>._))
                .Returns((SalesOrder)null!);

            A.CallTo(() => _unitOfWork.SalesOrders.Add(A<SalesOrder>._))
                .ReturnsLazily((SalesOrder order) =>
                {
                    order.ID = 10;
                    return order;
                });

            A.CallTo(() => _unitOfWork.SalesOrderItems.Add(A<SalesOrderItem>._))
                .ReturnsLazily((SalesOrderItem item) =>
                {
                    item.ID = 20;
                    return item;
                });

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.CreateSalesOrder(data);

            Assert.True(result.Succeeded);
            A.CallTo(() => _unitOfWork.SalesOrders.Add(
                A<SalesOrder>.That.Matches(o =>
                    o.CustomerID == "customer-1" &&
                    o.SalesOrderStatus == SalesOrderStatus.Pending)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task CreateSalesOrder_SalesOrderAddFails_ReturnsFailure()
        {
            var data = new CreateSalesOrderDTO
            {
                ProductID = 1,
                Quantity = 2
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(new Product { ID = 1, SellingPrice = 100 });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(new Stock { ProductID = 1, Quantity = 10 });

            A.CallTo(() => _unitOfWork.SalesOrders.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesOrder, bool>>>._))
                .Returns((SalesOrder)null!);

            A.CallTo(() => _unitOfWork.SalesOrders.Add(A<SalesOrder>._))
                .Returns((SalesOrder)null!);

            var result = await _service.CreateSalesOrder(data);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ConfirmSalesOrder_OrderDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns((SalesOrder)null!);

            var result = await _service.ConfirmSalesOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ConfirmSalesOrder_OrderIsNotPending_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Confirmed
                });

            var result = await _service.ConfirmSalesOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ConfirmSalesOrder_ProductDoesNotExist_ReturnsFailure()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Pending,
                SalesOrderItems = new List<SalesOrderItem>
                {
                    new() { ProductID = 5, Quantity = 2 }
                }
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(order);

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns((Product)null!);

            var result = await _service.ConfirmSalesOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ConfirmSalesOrder_InsufficientStock_ReturnsFailure()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Pending,
                SalesOrderItems = new List<SalesOrderItem>
                {
                    new() { ProductID = 5, Quantity = 10 }
                }
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(order);

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(new Product { ID = 5 });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(new Stock { ProductID = 5, Quantity = 5 });

            var result = await _service.ConfirmSalesOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ConfirmSalesOrder_ValidOrder_ReservesStockAndConfirmsOrder()
        {
            var stock = new Stock
            {
                ProductID = 5,
                Quantity = 10,
                ReservedQuantity = 0
            };

            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Pending,
                SalesOrderItems = new List<SalesOrderItem>
                {
                    new() { ProductID = 5, Quantity = 3 }
                }
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(order);

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(new Product { ID = 5, IsActive = true });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(stock);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.ConfirmSalesOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesOrderStatus.Confirmed, order.SalesOrderStatus);
            Assert.Equal(3, stock.ReservedQuantity);
        }

        [Fact]
        public async Task CancelSalesOrder_OrderDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns((SalesOrder)null!);

            var result = await _service.CancelSalesOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelSalesOrder_PendingOrder_CancelsOrder()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Pending,
                SalesOrderItems = new List<SalesOrderItem>()
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(order);

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns((Delivery)null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.CancelSalesOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesOrderStatus.Cancelled, order.SalesOrderStatus);
        }

        [Fact]
        public async Task CancelSalesOrder_ConfirmedOrder_ReleasesReservedStock()
        {
            var stock = new Stock
            {
                ProductID = 5,
                Quantity = 10,
                ReservedQuantity = 3
            };

            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Confirmed,
                SalesOrderItems = new List<SalesOrderItem>
                {
                    new() { ProductID = 5, Quantity = 3 }
                }
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(DomainLayer.Statics.Dependencies.SalesOrderItems)))
                .Returns(order);

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(new Product { ID = 5, IsActive = true });

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(stock);

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns((Delivery)null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.CancelSalesOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesOrderStatus.Cancelled, order.SalesOrderStatus);
            Assert.Equal(0, stock.ReservedQuantity);
        }
    }
}