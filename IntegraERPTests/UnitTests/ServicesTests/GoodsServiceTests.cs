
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
    public class GoodsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly ILogger<GoodsService> _logger;
        private readonly GoodsService _service;

        public GoodsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();
            _logger = A.Fake<ILogger<GoodsService>>();

            _service = new GoodsService(
                _unitOfWork,
                _journalEntriesService,
                _logger);
        }

        private static PurchaseOrderStatus GetReceivableStatus()
        {
            return Enum.GetValues<PurchaseOrderStatus>()
                .First(x =>
                    x != PurchaseOrderStatus.Pending &&
                    x != PurchaseOrderStatus.Cancelled);
        }

        private static PurchaseOrder CreatePurchaseOrder(
            PurchaseOrderStatus? status = null)
        {
            return new PurchaseOrder
            {
                ID = 1,
                SupplierID = 10,
                PurchaseOrderStatus = status ?? GetReceivableStatus(),
                TotalQuantity = 10,
                ReceivedQuantity = 0,
                PurchaseOrderItems = new List<PurchaseOrderItem>
                {
                    new()
                    {
                        ID = 1,
                        PurchaseOrderID = 1,
                        RawMaterialID = 5,
                        Quantity = 10,
                        Received = 0
                    }
                }
            };
        }

        private static Warehouse CreateWarehouse()
        {
            return new Warehouse
            {
                ID = 1,
                Name = WarehousesNames.MainWarehouse,
                Address = "Main warehouse",
                IsActive = true
            };
        }

        private static Payment CreatePayment(
            PaymentMethods method = PaymentMethods.CashOnDeleviery)
        {
            return new Payment
            {
                ID = 1,
                SupplierID = 10,
                Amount = 1000,
                PaymentMethod = method
            };
        }

        private void SetupValidScenario(
            PurchaseOrder? order = null,
            Payment? payment = null,
            Stock? stock = null)
        {
            order ??= CreatePurchaseOrder();
            payment ??= CreatePayment();

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(
                1, nameof(Dependencies.PurchaseOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(CreateWarehouse()));

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult(payment));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .ReturnsLazily((StockMovement movement) =>
                    Task.FromResult(movement));

            A.CallTo(() => _unitOfWork.GoodsReceipts.Add(A<GoodsReceipt>._))
                .ReturnsLazily((GoodsReceipt receipt) =>
                    Task.FromResult(receipt));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = true
                }));
        }

        // ---------------- ReceiveGoods ----------------

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenPurchaseOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(
                1, nameof(Dependencies.PurchaseOrderItems)))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal("No purchase order exist with id: 1.", result.Error);
        }

        [Theory]
        [InlineData(PurchaseOrderStatus.Pending)]
        [InlineData(PurchaseOrderStatus.Cancelled)]
        public async Task ReceiveGoods_ShouldFail_WhenPurchaseOrderIsPendingOrCancelled(
            PurchaseOrderStatus status)
        {
            var order = CreatePurchaseOrder(status);

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(
                1, nameof(Dependencies.PurchaseOrderItems)))
                .Returns(Task.FromResult(order));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Purcahse order still pending or may be cancelled.",
                result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenRawMaterialDoesNotBelongToPurchaseOrder()
        {
            var order = CreatePurchaseOrder();

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(
                1, nameof(Dependencies.PurchaseOrderItems)))
                .Returns(Task.FromResult(order));

            var result = await _service.ReceiveGoods(1, 99, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "No purchase order exist has a raw material with id: 99.",
                result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenWarehouseDoesNotExist()
        {
            var order = CreatePurchaseOrder();

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(
                1, nameof(Dependencies.PurchaseOrderItems)))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult<Warehouse>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Contains("No warehouse exist", result.Error);
        }

        [Theory]
        [InlineData(8, 3)]
        [InlineData(10, 1)]
        public async Task ReceiveGoods_ShouldFail_WhenQuantityExceedsRequiredQuantity(
            int orderReceived,
            int itemReceived)
        {
            var order = CreatePurchaseOrder();
            order.ReceivedQuantity = orderReceived;
            order.PurchaseOrderItems![0].Received = itemReceived;

            SetupValidScenario(order: order);

            var result = await _service.ReceiveGoods(1, 5, 3);

            Assert.False(result.Succeeded);
            Assert.Equal("Quantity is biger than the required.", result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenPaymentDoesNotExist()
        {
            var order = CreatePurchaseOrder();

            SetupValidScenario(order: order);

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns(Task.FromResult<Payment>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal("No payment for supplier id: 10.", result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenJournalEntryCreationFails()
        {
            var order = CreatePurchaseOrder();
            var payment = CreatePayment();

            SetupValidScenario(order, payment);

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry failed."
                }));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry failed.", result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenAddingNewStockFails()
        {
            var order = CreatePurchaseOrder();

            SetupValidScenario(order: order);

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding stock.",
                result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenAddingStockMovementFails()
        {
            var order = CreatePurchaseOrder();
            var stock = new Stock
            {
                ID = 1,
                RawMaterialID = 5,
                WarehouseID = 1,
                Quantity = 10
            };

            SetupValidScenario(order: order, stock: stock);

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult<StockMovement>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding stock movement.",
                result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenAddingGoodsReceiptFails()
        {
            var order = CreatePurchaseOrder();
            var stock = new Stock
            {
                ID = 1,
                RawMaterialID = 5,
                WarehouseID = 1,
                Quantity = 10
            };

            SetupValidScenario(order: order, stock: stock);

            A.CallTo(() => _unitOfWork.GoodsReceipts.Add(A<GoodsReceipt>._))
                .Returns(Task.FromResult<GoodsReceipt>(null!));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding goods receipt.",
                result.Error);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldSucceed_WhenCreatingNewStock()
        {
            var order = CreatePurchaseOrder();

            SetupValidScenario(order: order);

            Stock? addedStock = null;

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Invokes((Stock stock) => addedStock = stock)
                .ReturnsLazily((Stock stock) => Task.FromResult(stock));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.True(result.Succeeded);

            Assert.NotNull(addedStock);
            Assert.Equal(5, addedStock.Quantity);
            Assert.Equal(5, addedStock.RawMaterialID);
            Assert.Equal(1, addedStock.WarehouseID);

            Assert.Equal(5, order.ReceivedQuantity);
            Assert.Equal(5, order.PurchaseOrderItems![0].Received);
            Assert.Equal(
                PurchaseOrderStatus.PartiallyReceived,
                order.PurchaseOrderStatus);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldSucceed_WhenUpdatingExistingStock()
        {
            var order = CreatePurchaseOrder();

            var stock = new Stock
            {
                ID = 1,
                RawMaterialID = 5,
                WarehouseID = 1,
                Quantity = 10
            };

            SetupValidScenario(order: order, stock: stock);

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.True(result.Succeeded);
            Assert.Equal(15, stock.Quantity);

            Assert.Equal(5, order.ReceivedQuantity);
            Assert.Equal(5, order.PurchaseOrderItems![0].Received);

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task ReceiveGoods_ShouldSetPurchaseOrderStatusToReceived_WhenAllGoodsReceived()
        {
            var order = CreatePurchaseOrder();
            order.TotalQuantity = 10;
            order.ReceivedQuantity = 5;
            order.PurchaseOrderItems![0].Received = 5;

            var stock = new Stock
            {
                RawMaterialID = 5,
                WarehouseID = 1,
                Quantity = 10
            };

            SetupValidScenario(order: order, stock: stock);

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.True(result.Succeeded);
            Assert.Equal(10, order.ReceivedQuantity);
            Assert.Equal(10, order.PurchaseOrderItems[0].Received);
            Assert.Equal(PurchaseOrderStatus.Received, order.PurchaseOrderStatus);
        }

        [Fact]
        public async Task ReceiveGoods_ShouldFail_WhenCommitFails()
        {
            var order = CreatePurchaseOrder();

            var stock = new Stock
            {
                ID = 1,
                RawMaterialID = 5,
                WarehouseID = 1,
                Quantity = 10
            };

            SetupValidScenario(order: order, stock: stock);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.ReceiveGoods(1, 5, 5);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "An error ouccred while saving the operations in db.",
                result.Error);
        }
    }
}
