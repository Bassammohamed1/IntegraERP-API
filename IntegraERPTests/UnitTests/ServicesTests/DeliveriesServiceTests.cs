
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class DeliveriesServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsersService _usersService;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly ILogger<DeliveriesService> _logger;
        private readonly DeliveriesService _service;

        public DeliveriesServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _usersService = A.Fake<IUsersService>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();
            _logger = A.Fake<ILogger<DeliveriesService>>();

            _service = new DeliveriesService(
                _unitOfWork,
                _usersService,
                _journalEntriesService,
                _logger);
        }

        private static SalesOrder CreateSalesOrder(
            int id = 1,
            SalesOrderStatus status = SalesOrderStatus.Confirmed)
        {
            return new SalesOrder
            {
                ID = id,
                CustomerID = "customer-1",
                SalesOrderStatus = status,
                TotalQuantity = 10,
                DeliveredQuantity = 0,
                SalesOrderItems = new List<SalesOrderItem>
                {
                    new()
                    {
                        ID = 1,
                        ProductID = 1,
                        Quantity = 10,
                        Delivered = 0
                    }
                }
            };
        }

        private static ShippingDeliveryDTO CreateShippingDTO()
        {
            return new ShippingDeliveryDTO
            {
                SalesOrderID = 1,
                ShippingOrderItems = new List<ShippingOrderItemDTO>
                {
                    new() { ProductID = 1, Quantity = 5 }
                }
            };
        }

        // ---------------- CreateDelivery ----------------

        [Fact]
        public async Task CreateDelivery_ShouldFail_WhenSalesOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult<SalesOrder>(null!));

            var result = await _service.CreateDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No sales order exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task CreateDelivery_ShouldFail_WhenDeliveryAlreadyExists()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(new Delivery()));

            var result = await _service.CreateDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Delivery already was created for sales order with id: 1.",
                result.Error);
        }

        [Fact]
        public async Task CreateDelivery_ShouldFail_WhenSalesOrderIsNotConfirmed()
        {
            var order = CreateSalesOrder(
                status: SalesOrderStatus.Pending);

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult<Delivery>(null!));

            var result = await _service.CreateDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Contains("is Pending", result.Error);
        }

        [Fact]
        public async Task CreateDelivery_ShouldSucceed_WhenOrderIsConfirmed()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult<Delivery>(null!));

            A.CallTo(() => _usersService.GetDeliverer())
                .Returns(Task.FromResult("deliverer-1"));

            A.CallTo(() => _unitOfWork.Deliveries.Add(A<Delivery>._))
                .Returns(Task.FromResult(new Delivery()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreateDelivery(1);

            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task CreateDelivery_ShouldFail_WhenCommitFails()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult<Delivery>(null!));

            A.CallTo(() => _usersService.GetDeliverer())
                .Returns(Task.FromResult("deliverer-1"));

            A.CallTo(() => _unitOfWork.Deliveries.Add(A<Delivery>._))
                .Returns(Task.FromResult(new Delivery()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.CreateDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding delivery in db.",
                result.Error);
        }

        // ---------------- ShipDelivery ----------------

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenSalesOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult<SalesOrder>(null!));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Equal("No sales order exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenSalesInvoiceDoesNotExist()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult<SalesInvoice>(null!));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Contains("no sales invoice", result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenProductIdsDoNotMatch()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(new SalesInvoice { ID = 1 }));

            A.CallTo(() => _unitOfWork.Payments.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Payment>>(
                    new List<Payment> { new() }));

            var dto = new ShippingDeliveryDTO
            {
                SalesOrderID = 1,
                ShippingOrderItems = new List<ShippingOrderItemDTO>
                {
                    new() { ProductID = 99, Quantity = 5 }
                }
            };

            var result = await _service.ShipDelivery(dto);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Product ids don't match with the existing sales order id.",
                result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenProductDoesNotExist()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(new SalesInvoice { ID = 1 }));

            A.CallTo(() => _unitOfWork.Payments.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Payment>>(
                    new List<Payment> { new() }));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Equal("No product exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenStockDoesNotExist()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(new SalesInvoice { ID = 1 }));

            A.CallTo(() => _unitOfWork.Payments.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Payment>>(
                    new List<Payment> { new() }));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product()));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Equal("No avaliable stock for a product with id: 1.", result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenShippingQuantityExceedsReservedQuantity()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(new SalesInvoice { ID = 1 }));

            A.CallTo(() => _unitOfWork.Payments.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Payment>>(
                    new List<Payment> { new() }));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product()));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 1,
                    Quantity = 10,
                    ReservedQuantity = 2
                }));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Contains("Shipping quantity must be less than or equal reserved quantity", result.Error);
        }

        [Fact]
        public async Task ShipDelivery_ShouldFail_WhenDeliveryDoesNotExist()
        {
            var order = CreateSalesOrder();

            A.CallTo(() => _unitOfWork.SalesOrders.Get(
                1, nameof(Dependencies.SalesOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(new SalesInvoice { ID = 1 }));

            A.CallTo(() => _unitOfWork.Payments.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<Payment>>(
                    new List<Payment> { new() }));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product()));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 1,
                    Quantity = 10,
                    ReservedQuantity = 10
                }));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(new Warehouse { ID = 1 }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult<Delivery>(null!));

            var result = await _service.ShipDelivery(CreateShippingDTO());

            Assert.False(result.Succeeded);
            Assert.Equal("No exist delivery for a sales order with id: 1.", result.Error);
        }

        // ---------------- CompleteSalesOrderDelivery ----------------

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenSalesOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult<SalesOrder>(null!));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No sales order exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenDeliveryDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(CreateSalesOrder()));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult<Delivery>(null!));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No delivery exist for sales order with id: 1.", result.Error);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenDeliveryIsNotShipped()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(CreateSalesOrder()));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(new Delivery
                {
                    DeliveryStatus = DeliveryStatus.Pending
                }));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Contains("Delivery status", result.Error);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenPaymentDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(CreateSalesOrder()));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(new Delivery
                {
                    DeliveryStatus = DeliveryStatus.Shipped
                }));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<Payment>(null!));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Contains("No payment exist", result.Error);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenJournalEntryCreationFails()
        {
            var order = CreateSalesOrder();
            var delivery = new Delivery
            {
                DeliveryStatus = DeliveryStatus.Shipped,
                TotalShippedQuantity = 5
            };

            var payment = new Payment
            {
                CustomerID = order.CustomerID,
                PaymentMethod = PaymentMethods.CashOnDeleviery,
                Amount = 100
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(delivery));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult(payment));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry failed."
                }));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry failed.", result.Error);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldSucceed_WhenPaymentIsCashOnDelivery()
        {
            var order = CreateSalesOrder();
            var delivery = new Delivery
            {
                DeliveryStatus = DeliveryStatus.Shipped,
                TotalShippedQuantity = 10
            };

            var payment = new Payment
            {
                CustomerID = order.CustomerID,
                PaymentMethod = PaymentMethods.CashOnDeleviery,
                Amount = 100
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(delivery));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult(payment));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.True(result.Succeeded);
            Assert.Equal(PaymentStatus.Completed, payment.PaymentStatus);
            Assert.Equal(SalesOrderStatus.Delivered, order.SalesOrderStatus);
            Assert.Equal(DeliveryStatus.Deliverred, delivery.DeliveryStatus);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldSetPartiallyDelivered_WhenNotAllQuantityDelivered()
        {
            var order = CreateSalesOrder();
            var delivery = new Delivery
            {
                DeliveryStatus = DeliveryStatus.Shipped,
                TotalShippedQuantity = 5
            };

            var payment = new Payment
            {
                CustomerID = order.CustomerID,
                PaymentMethod = PaymentMethods.CashOnDeleviery,
                Amount = 100
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(delivery));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult(payment));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesOrderStatus.PartiallyDelivered, order.SalesOrderStatus);
        }

        [Fact]
        public async Task CompleteSalesOrderDelivery_ShouldFail_WhenCommitFails()
        {
            var order = CreateSalesOrder();
            var delivery = new Delivery
            {
                DeliveryStatus = DeliveryStatus.Shipped,
                TotalShippedQuantity = 10
            };

            var payment = new Payment
            {
                CustomerID = order.CustomerID,
                PaymentMethod = PaymentMethods.CashOnDeleviery,
                Amount = 100
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Deliveries.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Delivery, bool>>>._))
                .Returns(Task.FromResult(delivery));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult(payment));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.CompleteSalesOrderDelivery(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while saving the operations in db.",
                result.Error);
        }
    }
}
