
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class ProductionOrdersServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly ProductionOrdersService _service;

        public ProductionOrdersServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();

            _service = new ProductionOrdersService(
                _unitOfWork,
                _journalEntriesService,
                A.Fake<ILogger<ProductionOrdersService>>());
        }

        // -------------------- GetAll --------------------

        [Fact]
        public async Task GetAll_ReturnsProductionOrders()
        {
            var orders = new List<ProductionOrder>
            {
                new() { ID = 1 },
                new() { ID = 2 }
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<ProductionOrder>>(orders));

            var result = await _service.GetAll(1, 10, null, null, null);

            Assert.Equal(2, result.Count());
        }

        // -------------------- CreateProductionOrder --------------------

        [Fact]
        public async Task CreateProductionOrder_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.CreateProductionOrder(1, 10);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreateProductionOrder_ReturnsFailure_WhenWarehouseDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult<Warehouse>(null!));

            var result = await _service.CreateProductionOrder(1, 10);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreateProductionOrder_ReturnsFailure_WhenAddingOrderFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(new Warehouse { ID = 1 }));

            A.CallTo(() => _unitOfWork.ProductionOrders.Add(A<ProductionOrder>._))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.CreateProductionOrder(1, 10);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreateProductionOrder_ReturnsSuccess_WhenOrderIsCreated()
        {
            var order = new ProductionOrder
            {
                ID = 1,
                ProductID = 1,
                WarehouseID = 2,
                Quantity = 10,
                ProductionOrderStatus = ProductionOrderStatus.Planned
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(new Warehouse { ID = 2 }));

            A.CallTo(() => _unitOfWork.ProductionOrders.Add(A<ProductionOrder>._))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreateProductionOrder(1, 10);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
        }

        [Fact]
        public async Task CreateProductionOrder_ReturnsFailure_WhenCommitFails()
        {
            var order = new ProductionOrder { ID = 1 };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                A<Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(new Warehouse { ID = 2 }));

            A.CallTo(() => _unitOfWork.ProductionOrders.Add(A<ProductionOrder>._))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.CreateProductionOrder(1, 10);

            Assert.False(result.Succeeded);
        }

        // -------------------- StartProduction --------------------

        [Fact]
        public async Task StartProduction_ReturnsFailure_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.StartProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task StartProduction_ReturnsFailure_WhenOrderIsNotPlanned()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductionOrderStatus = ProductionOrderStatus.Completed
                }));

            var result = await _service.StartProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task StartProduction_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 5,
                    ProductionOrderStatus = ProductionOrderStatus.Planned
                }));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.StartProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task StartProduction_ReturnsSuccess_WhenOrderStarts()
        {
            var order = new ProductionOrder
            {
                ID = 1,
                ProductID = 5,
                ProductionOrderStatus = ProductionOrderStatus.Planned
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult(new Product { ID = 5 }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.StartProduction(1);

            Assert.True(result.Succeeded);
            Assert.Equal(ProductionOrderStatus.InProgress, order.ProductionOrderStatus);
            Assert.NotNull(order.StartDate);
        }

        // -------------------- CompleteProduction --------------------

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenOrderIsNotInProgress()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductionOrderStatus = ProductionOrderStatus.Planned
                }));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 5,
                    ProductionOrderStatus = ProductionOrderStatus.InProgress
                }));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenProductStockDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 5,
                    ProductionOrderStatus = ProductionOrderStatus.InProgress
                }));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult(new Product { ID = 5 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenAddingProductionOutputFails()
        {
            SetupCompletingProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOutputs.Add(A<ProductionOutput>._))
                .Returns(Task.FromResult<ProductionOutput>(null!));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenJournalEntryCreationFails()
        {
            SetupCompletingProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOutputs.Add(A<ProductionOutput>._))
                .Returns(Task.FromResult(new ProductionOutput { ID = 1 }));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry failed."
                }));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry failed.", result.Error);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsFailure_WhenAddingStockMovementFails()
        {
            SetupCompletingProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOutputs.Add(A<ProductionOutput>._))
                .Returns(Task.FromResult(new ProductionOutput { ID = 1 }));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult<StockMovement>(null!));

            var result = await _service.CompleteProduction(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CompleteProduction_ReturnsSuccess_WhenProductionIsCompleted()
        {
            var order = SetupCompletingProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOutputs.Add(A<ProductionOutput>._))
                .Returns(Task.FromResult(new ProductionOutput
                {
                    ID = 1,
                    Quantity = 10,
                    ProductionOrderID = 1,
                    ProductID = 5,
                    WarehouseID = 2
                }));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                null, A<List<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CompleteProduction(1);

            Assert.True(result.Succeeded);
            Assert.Equal(ProductionOrderStatus.Completed, order.ProductionOrderStatus);
            Assert.Equal(10, order.ProducedQuantity);
            Assert.NotNull(result.Model);
        }

        // -------------------- CancelProductionOrder --------------------

        [Fact]
        public async Task CancelProductionOrder_ReturnsFailure_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.CancelProductionOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelProductionOrder_ReturnsFailure_WhenAlreadyCancelled()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 5,
                    ProductionOrderStatus = ProductionOrderStatus.Cancelled
                }));

            var result = await _service.CancelProductionOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelProductionOrder_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 5,
                    ProductionOrderStatus = ProductionOrderStatus.Planned
                }));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.CancelProductionOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelProductionOrder_ReturnsSuccess_WhenPlannedOrderIsCancelled()
        {
            var order = new ProductionOrder
            {
                ID = 1,
                ProductID = 5,
                ProductionOrderStatus = ProductionOrderStatus.Planned
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult(new Product { ID = 5 }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CancelProductionOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(ProductionOrderStatus.Cancelled, order.ProductionOrderStatus);
        }

        [Fact]
        public async Task CancelProductionOrder_ReturnsSuccess_WhenInProgressOrderHasConsumptions()
        {
            var order = new ProductionOrder
            {
                ID = 1,
                ProductID = 5,
                ProductionOrderStatus = ProductionOrderStatus.InProgress
            };

            var consumption = new MaterialConsumption
            {
                ID = 1,
                RawMaterialID = 10,
                Quantity = 5,
                ProductionOrderID = 1
            };

            var consumptions = new List<MaterialConsumption> { consumption };

            var rawMaterial = new RawMaterial { ID = 10, IsActive = false };
            var stock = new Stock
            {
                RawMaterialID = 10,
                Quantity = 20,
                WarehouseID = 3
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult(new Product { ID = 5 }));

            A.CallTo(() => _unitOfWork.MaterialsConsumption.GetAllByPredicate(
                A<Expression<Func<MaterialConsumption, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<MaterialConsumption>>(consumptions));

            A.CallTo(() => _unitOfWork.MaterialsConsumption.Delete(
                A<IEnumerable<MaterialConsumption>>._))
                .Returns(consumptions);

            A.CallTo(() => _unitOfWork.RawMaterials.Get(10))
                .Returns(Task.FromResult(rawMaterial));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CancelProductionOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(25, stock.Quantity);
            Assert.True(rawMaterial.IsActive);
            Assert.Equal(ProductionOrderStatus.Cancelled, order.ProductionOrderStatus);
        }

        private ProductionOrder SetupCompletingProductionOrder()
        {
            var order = new ProductionOrder
            {
                ID = 1,
                ProductID = 5,
                Quantity = 10,
                WarehouseID = 2,
                ProductionOrderStatus = ProductionOrderStatus.InProgress
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Products.Get(5))
                .Returns(Task.FromResult(new Product
                {
                    ID = 5,
                    IsActive = false,
                    SellingPrice = 100
                }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(new Stock
                {
                    ProductID = 5,
                    Quantity = 20,
                    WarehouseID = 2
                }));

            return order;
        }
    }
}
