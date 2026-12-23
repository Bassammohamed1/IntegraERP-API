
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using FakeItEasy;
using Xunit;
using System.Linq.Expressions;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class MaterialsConsumptionServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly IStocksService _stocksService;
        private readonly INotificationsService _notificationsService;
        private readonly ILogger<MaterialsConsumptionService> _logger;
        private readonly MaterialsConsumptionService _service;

        private ProductionOrder _productionOrder = null!;
        private RawMaterial _rawMaterial = null!;
        private Stock _stock = null!;

        public MaterialsConsumptionServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();
            _stocksService = A.Fake<IStocksService>();
            _notificationsService = A.Fake<INotificationsService>();
            _logger = A.Fake<ILogger<MaterialsConsumptionService>>();

            _service = new MaterialsConsumptionService(
                _unitOfWork,
                _journalEntriesService,
                _stocksService,
                _notificationsService,
                _logger);
        }

        // ---------------- FAILURE CASES ----------------

        [Fact]
        public async Task ConsumeMaterials_WhenProductionOrderDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No production order exists with id: 1.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenProductDoesNotExist_ReturnsFailure()
        {
            var order = CreateProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No product exists with id: 1.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenBOMDoesNotExist_ReturnsFailure()
        {
            SetupProductionOrderAndProduct();

            A.CallTo(() => _unitOfWork.BillOfMaterials.GetByPredicate(
                    A<Expression<Func<BillOfMaterial, bool>>>._,
                    nameof(Dependencies.BillOfMaterialItems)))
                .Returns(Task.FromResult<BillOfMaterial>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "No product bill of material exists with id: 1.",
                result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenMaterialAvailabilityCheckFails_ReturnsFailure()
        {
            SetupValidScenario();

            A.CallTo(() => _stocksService.CheckMaterialAvailability(1))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Insufficient raw material stock."
                }));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Insufficient raw material stock.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenRawMaterialDoesNotExist_ReturnsFailure()
        {
            SetupProductionOrderAndProduct();
            SetupBOM();

            A.CallTo(() => _stocksService.CheckMaterialAvailability(1))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No raw material exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenStockDoesNotExist_ReturnsFailure()
        {
            SetupProductionOrderAndProduct();
            SetupBOM();

            A.CallTo(() => _stocksService.CheckMaterialAvailability(1))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(CreateRawMaterial()));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No stock avaliable for raw material with id: 1.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenNotificationCreationFails_ReturnsFailure()
        {
            SetupValidScenario(stockQuantity: 20, minimumStockLevel: 15);

            A.CallTo(() => _notificationsService.CreateNotification(1, null, 1))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = false }));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while creating notification for raw material.",
                result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenAddingMaterialConsumptionFails_ReturnsFailure()
        {
            SetupValidScenario();

            A.CallTo(() => _unitOfWork.MaterialsConsumption.Add(
                    A<MaterialConsumption>._))
                .Returns(Task.FromResult<MaterialConsumption>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding material consumption.",
                result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenAddingStockMovementFails_ReturnsFailure()
        {
            SetupValidScenario();

            A.CallTo(() => _unitOfWork.StockMovements.Add(
                    A<StockMovement>._))
                .Returns(Task.FromResult<StockMovement>(null!));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding stock movement.",
                result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenCreatingJournalEntryFails_ReturnsFailure()
        {
            SetupValidScenario();

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    null, A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry creation failed."
                }));

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry creation failed.", result.Error);
        }

        [Fact]
        public async Task ConsumeMaterials_WhenCommitFails_ReturnsFailure()
        {
            SetupValidScenario();

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.ConsumeMaterials(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while saving the operations in db.",
                result.Error);
        }

        // ---------------- SUCCESS CASES ----------------

        [Fact]
        public async Task ConsumeMaterials_WithValidData_ConsumesStockAndCreatesConsumption()
        {
            SetupValidScenario(stockQuantity: 100, minimumStockLevel: 5);

            MaterialConsumption? addedConsumption = null;

            A.CallTo(() => _unitOfWork.MaterialsConsumption.Add(
                    A<MaterialConsumption>._))
                .Invokes((MaterialConsumption consumption) =>
                    addedConsumption = consumption)
                .ReturnsLazily((MaterialConsumption consumption) =>
                    Task.FromResult(consumption));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.ConsumeMaterials(1);

            Assert.True(result.Succeeded);

            // Production quantity: 5
            // BOM quantity per product: 2
            // Total consumed: 10
            Assert.Equal(90, _stock.Quantity);

            Assert.NotNull(addedConsumption);
            Assert.Equal(10, addedConsumption!.Quantity);
            Assert.Equal(1, addedConsumption.RawMaterialID);
            Assert.Equal(1, addedConsumption.ProductionOrderID);
            Assert.Equal(1, addedConsumption.WarehouseID);

            A.CallTo(() => _unitOfWork.MaterialsConsumption.Add(
                    A<MaterialConsumption>._))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task ConsumeMaterials_WithValidData_CreatesStockMovement()
        {
            SetupValidScenario();

            StockMovement? addedMovement = null;

            A.CallTo(() => _unitOfWork.StockMovements.Add(
                    A<StockMovement>._))
                .Invokes((StockMovement movement) =>
                    addedMovement = movement)
                .ReturnsLazily((StockMovement movement) =>
                    Task.FromResult(movement));

            var result = await _service.ConsumeMaterials(1);

            Assert.True(result.Succeeded);
            Assert.NotNull(addedMovement);
            Assert.Equal(10, addedMovement!.Quantity);
            Assert.Equal(MovementType.StockOut, addedMovement.MovementType);
            Assert.Equal(1, addedMovement.RawMaterialID);
            Assert.Equal(1, addedMovement.WarehouseID);
            Assert.Equal("SOUT RM-1", addedMovement.ReferenceNumber);
        }

        [Fact]
        public async Task ConsumeMaterials_WithValidData_CreatesJournalEntry()
        {
            SetupValidScenario();

            var result = await _service.ConsumeMaterials(1);

            Assert.True(result.Succeeded);

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    null,
                    A<IEnumerable<CreateJournalEntryLineDTO>>.That.Matches(lines =>
                        lines.Count() == 2 &&
                        lines.Any(x => x.AccountID == 11 && x.Debit == 100 && x.Credit == 0) &&
                        lines.Any(x => x.AccountID == 3 && x.Debit == 0 && x.Credit == 100))))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task ConsumeMaterials_WhenStockBecomesZero_CreatesOutOfStockNotification()
        {
            SetupValidScenario(stockQuantity: 10, minimumStockLevel: 0);

            var result = await _service.ConsumeMaterials(1);

            Assert.True(result.Succeeded);
            Assert.Equal(0, _stock.Quantity);
            Assert.False(_rawMaterial.IsActive);

            A.CallTo(() => _notificationsService.CreateNotification(1, null, 2))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task ConsumeMaterials_WhenStockFallsBelowMinimum_CreatesLowStockNotification()
        {
            SetupValidScenario(stockQuantity: 20, minimumStockLevel: 15);

            var result = await _service.ConsumeMaterials(1);

            Assert.True(result.Succeeded);
            Assert.Equal(10, _stock.Quantity);

            A.CallTo(() => _notificationsService.CreateNotification(1, null, 1))
                .MustHaveHappenedOnceExactly();
        }

        // ---------------- HELPERS ----------------

        private void SetupProductionOrderAndProduct()
        {
            _productionOrder = CreateProductionOrder();

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(_productionOrder));

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));
        }

        private void SetupBOM()
        {
            var bom = new BillOfMaterial
            {
                ProductID = 1,
                BillOfMaterialItems = new List<BillOfMaterialItem>
                {
                    new()
                    {
                        RawMaterialID = 1,
                        Quantity = 2
                    }
                }
            };

            A.CallTo(() => _unitOfWork.BillOfMaterials.GetByPredicate(
                    A<Expression<Func<BillOfMaterial, bool>>>._,
                    nameof(Dependencies.BillOfMaterialItems)))
                .Returns(Task.FromResult(bom));
        }

        private void SetupValidScenario(
            int stockQuantity = 100,
            int minimumStockLevel = 5)
        {
            SetupProductionOrderAndProduct();
            SetupBOM();

            _rawMaterial = CreateRawMaterial(minimumStockLevel);

            _stock = new Stock
            {
                ID = 1,
                Quantity = stockQuantity,
                ReservedQuantity = 0,
                RawMaterialID = 1,
                WarehouseID = 1
            };

            A.CallTo(() => _stocksService.CheckMaterialAvailability(1))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(_rawMaterial));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(_stock));

            A.CallTo(() => _notificationsService.CreateNotification(
                    A<int>._, null, A<int>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.MaterialsConsumption.Add(
                    A<MaterialConsumption>._))
                .ReturnsLazily((MaterialConsumption consumption) =>
                    Task.FromResult(consumption));

            A.CallTo(() => _unitOfWork.StockMovements.Add(
                    A<StockMovement>._))
                .ReturnsLazily((StockMovement movement) =>
                    Task.FromResult(movement));

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    null, A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult { Succeeded = true }));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);
        }

        private static ProductionOrder CreateProductionOrder()
        {
            return new ProductionOrder
            {
                ID = 1,
                ProductID = 1,
                Quantity = 5
            };
        }

        private static RawMaterial CreateRawMaterial(int minimumStockLevel = 5)
        {
            return new RawMaterial
            {
                ID = 1,
                MinimumStockLevel = minimumStockLevel,
                PurchasePrice = 10,
                IsActive = true
            };
        }
    }
}
