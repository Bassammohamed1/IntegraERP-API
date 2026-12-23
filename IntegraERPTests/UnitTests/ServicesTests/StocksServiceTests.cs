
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
    public class StocksServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationsService _notificationsService;
        private readonly ILogger<StocksService> _logger;
        private readonly StocksService _service;

        public StocksServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _notificationsService = A.Fake<INotificationsService>();
            _logger = A.Fake<ILogger<StocksService>>();

            _service = new StocksService(
                _unitOfWork,
                _notificationsService,
                _logger);
        }

        // -------------------- GetByID --------------------

        [Fact]
        public async Task GetByID_ReturnsStock_WhenStockExists()
        {
            var stock = new Stock { ID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.Stocks.Get(1))
                .Returns(Task.FromResult(stock));

            var result = await _service.GetByID(1);

            Assert.Equal(stock, result);
        }

        // -------------------- GetAll --------------------

        [Fact]
        public async Task GetAll_ReturnsStocks()
        {
            var stocks = new List<Stock>
            {
                new() { ID = 1, Quantity = 10 },
                new() { ID = 2, Quantity = 20 }
            };

            A.CallTo(() => _unitOfWork.Stocks.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Stock>>(stocks));

            var result = await _service.GetAll(1, 10, null, null, null);

            Assert.Equal(2, result.Count());
        }

        // -------------------- AddStock --------------------

        [Fact]
        public async Task AddStock_ReturnsSuccess_WhenProductStockIsAdded()
        {
            var product = new Product { ID = 1, IsActive = true };
            var stock = new Stock { ID = 1, ProductID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddStock(new CreateStockDTO
            {
                ProductID = 1,
                Quantity = 20,
                WarehouseID = 1,
                ReservedQuantity = 0
            });

            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task AddStock_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.AddStock(new CreateStockDTO
            {
                ProductID = 1,
                Quantity = 20,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
            Assert.Contains("No product", result.Error);
        }

        [Fact]
        public async Task AddStock_ReturnsFailure_WhenRawMaterialDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.AddStock(new CreateStockDTO
            {
                RawMaterialID = 1,
                Quantity = 20,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
            Assert.Contains("No raw material", result.Error);
        }

        [Fact]
        public async Task AddStock_ReturnsFailure_WhenStockAddFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.AddStock(new CreateStockDTO
            {
                ProductID = 1,
                Quantity = 20,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
            Assert.Contains("Something went wrong while saving the operations in db.", result.Error);
        }

        [Fact]
        public async Task AddStock_ReturnsFailure_WhenStockMovementAddFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Returns(Task.FromResult(new Stock { ID = 1 }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult<StockMovement>(null!));

            var result = await _service.AddStock(new CreateStockDTO
            {
                ProductID = 1,
                Quantity = 20,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
            Assert.Contains("stock movement", result.Error);
        }

        [Fact]
        public async Task AddStock_ReturnsFailure_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<Stock>._))
                .Returns(Task.FromResult(new Stock { ID = 1 }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddStock(new CreateStockDTO
            {
                ProductID = 1,
                Quantity = 20,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
            Assert.Contains("saving", result.Error);
        }

        // -------------------- AddStocks --------------------

        [Fact]
        public async Task AddStocks_ReturnsSuccess_WhenStocksAreAdded()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<IEnumerable<Stock>>._))
                .Returns(Task.FromResult<IEnumerable<Stock>>(
                    new List<Stock> { new() { ID = 1 } }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<IEnumerable<StockMovement>>._))
                .Returns(Task.FromResult<IEnumerable<StockMovement>>(
                    new List<StockMovement> { new() }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddStocks(new List<CreateStockDTO>
            {
                new()
                {
                    ProductID = 1,
                    Quantity = 20,
                    WarehouseID = 1
                }
            });

            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task AddStocks_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.AddStocks(new List<CreateStockDTO>
            {
                new() { ProductID = 1, Quantity = 20, WarehouseID = 1 }
            });

            Assert.False(result.Succeeded);
            Assert.Contains("No product", result.Error);
        }

        [Fact]
        public async Task AddStocks_ReturnsFailure_WhenStocksAddFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<IEnumerable<Stock>>._))
                .Returns(Task.FromResult<IEnumerable<Stock>>(null!));

            var result = await _service.AddStocks(new List<CreateStockDTO>
            {
                new() { ProductID = 1, Quantity = 20, WarehouseID = 1 }
            });

            Assert.False(result.Succeeded);
            Assert.Contains("adding stocks", result.Error);
        }

        [Fact]
        public async Task AddStocks_ReturnsFailure_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1, IsActive = true }));

            A.CallTo(() => _unitOfWork.Stocks.Add(A<IEnumerable<Stock>>._))
                .Returns(Task.FromResult<IEnumerable<Stock>>(
                    new List<Stock> { new() }));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<IEnumerable<StockMovement>>._))
                .Returns(Task.FromResult<IEnumerable<StockMovement>>(
                    new List<StockMovement> { new() }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddStocks(new List<CreateStockDTO>
            {
                new() { ProductID = 1, Quantity = 20, WarehouseID = 1 }
            });

            Assert.False(result.Succeeded);
        }

        // -------------------- UpdateStock --------------------

        [Fact]
        public async Task UpdateStock_ReturnsSuccess_WhenStockIsUpdated()
        {
            var updatedStock = new Stock { ID = 1, Quantity = 30 };

            A.CallTo(() => _unitOfWork.Stocks.Update(A<Stock>._))
                .Returns(updatedStock);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateStock(1, new CreateStockDTO
            {
                Quantity = 30,
                WarehouseID = 1
            });

            Assert.True(result.Succeeded);
            Assert.Equal(updatedStock, result.Model);
        }

        [Fact]
        public async Task UpdateStock_ReturnsFailure_WhenUpdateFails()
        {
            A.CallTo(() => _unitOfWork.Stocks.Update(A<Stock>._))
                .Returns<Stock>(null!);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateStock(1, new CreateStockDTO
            {
                Quantity = 30,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateStock_ReturnsFailure_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Stocks.Update(A<Stock>._))
                .Returns(new Stock { ID = 1 });

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.UpdateStock(1, new CreateStockDTO
            {
                Quantity = 30,
                WarehouseID = 1
            });

            Assert.False(result.Succeeded);
        }

        // -------------------- DeleteStock --------------------

        [Fact]
        public async Task DeleteStock_ReturnsFailure_WhenStockDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Stocks.Get(1))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.DeleteStock(1);

            Assert.False(result.Succeeded);
            Assert.Contains("No stock", result.Error);
        }

        [Fact]
        public async Task DeleteStock_ReturnsSuccess_WhenProductStockIsDeleted()
        {
            var stock = new Stock
            {
                ID = 1,
                ProductID = 10,
                Quantity = 20,
                WarehouseID = 1
            };

            A.CallTo(() => _unitOfWork.Stocks.Get(1))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.Stocks.Delete(stock))
                .Returns(stock);

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Products.Get(10))
                .Returns(Task.FromResult(new Product { ID = 10, IsActive = true }));

            A.CallTo(() => _notificationsService.CreateNotification(null, 10, 2))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = true
                }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteStock(1);

            Assert.True(result.Succeeded);
            Assert.Equal(stock, result.Model);
        }

        [Fact]
        public async Task DeleteStock_ReturnsFailure_WhenStockMovementAddFails()
        {
            var stock = new Stock { ID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.Stocks.Get(1))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.Stocks.Delete(stock))
                .Returns(stock);

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult<StockMovement>(null!));

            var result = await _service.DeleteStock(1);

            Assert.False(result.Succeeded);
            Assert.Contains("stock movement", result.Error);
        }

        // -------------------- GetProductStock --------------------

        [Fact]
        public async Task GetProductStock_ReturnsStockDetails_WhenStockExists()
        {
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 20,
                ReservedQuantity = 5,
                WarehouseID = 2
            };

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.GetProductStock(1);

            Assert.NotNull(result);
            Assert.Equal(20, result.Quantity);
            Assert.Equal(5, result.ReservedQuantity);
            Assert.Equal(15, result.AvailableQuantity);
            Assert.Equal(1, result.ProductID);
            Assert.Equal(2, result.WarehouseID);
        }

        [Fact]
        public async Task GetProductStock_ReturnsNull_WhenStockDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.GetProductStock(1);

            Assert.Null(result);
        }

        // -------------------- GetRawMaterialStock --------------------

        [Fact]
        public async Task GetRawMaterialStock_ReturnsStockDetails_WhenStockExists()
        {
            var stock = new Stock
            {
                RawMaterialID = 1,
                Quantity = 30,
                ReservedQuantity = 10,
                WarehouseID = 2
            };

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.GetRawMaterialStock(1);

            Assert.NotNull(result);
            Assert.Equal(30, result.Quantity);
            Assert.Equal(10, result.ReservedQuantity);
            Assert.Equal(20, result.AvailableQuantity);
            Assert.Equal(1, result.RawMaterialID);
            Assert.Equal(2, result.WarehouseID);
        }

        // -------------------- ReserveStock --------------------

        [Fact]
        public async Task ReserveStock_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.ReserveStock(1, 5);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ReserveStock_ReturnsFailure_WhenStockDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.ReserveStock(1, 5);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ReserveStock_ReturnsSuccess_WhenQuantityCanBeReserved()
        {
            var product = new Product { ID = 1, IsActive = true };
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 20,
                ReservedQuantity = 5
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.ReserveStock(1, 5);

            Assert.True(result.Succeeded);
            Assert.Equal(10, stock.ReservedQuantity);
            Assert.Equal(10, stock.AvailableQuantity);
        }

        [Fact]
        public async Task ReserveStock_ReturnsFailure_WhenQuantityExceedsAvailableStock()
        {
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 10,
                ReservedQuantity = 5
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.ReserveStock(1, 6);

            Assert.False(result.Succeeded);
            Assert.Equal(5, stock.ReservedQuantity);
        }

        // -------------------- ReleaseReservedStock --------------------

        [Fact]
        public async Task ReleaseReservedStock_ReturnsSuccess_WhenQuantityIsReleased()
        {
            var product = new Product { ID = 1, IsActive = false };
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 20,
                ReservedQuantity = 10
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.ReleaseReservedStock(1, 5);

            Assert.True(result.Succeeded);
            Assert.Equal(5, stock.ReservedQuantity);
            Assert.True(product.IsActive);
        }

        [Fact]
        public async Task ReleaseReservedStock_ReturnsFailure_WhenQuantityExceedsReservedQuantity()
        {
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 20,
                ReservedQuantity = 5
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.ReleaseReservedStock(1, 6);

            Assert.False(result.Succeeded);
            Assert.Equal(5, stock.ReservedQuantity);
        }

        // -------------------- AdjustProductStock --------------------

        [Fact]
        public async Task AdjustProductStock_ReturnsSuccess_WhenIncreasingStock()
        {
            var product = new Product { ID = 1, IsActive = false };
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 10,
                WarehouseID = 2
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AdjustProductStock(1, 5, true, "Correction");

            Assert.True(result.Succeeded);
            Assert.Equal(15, stock.Quantity);
            Assert.True(product.IsActive);
        }

        [Fact]
        public async Task AdjustProductStock_ReturnsSuccess_WhenDecreasingStock()
        {
            var product = new Product { ID = 1, IsActive = true };
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 20,
                ReservedQuantity = 5,
                WarehouseID = 2
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AdjustProductStock(1, 5, false, "Correction");

            Assert.True(result.Succeeded);
            Assert.Equal(15, stock.Quantity);
        }

        [Fact]
        public async Task AdjustProductStock_ReturnsFailure_WhenDecreaseExceedsAvailableQuantity()
        {
            var stock = new Stock
            {
                ProductID = 1,
                Quantity = 10,
                ReservedQuantity = 5
            };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(new Product { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.AdjustProductStock(1, 6, false, "Correction");

            Assert.False(result.Succeeded);
            Assert.Equal(10, stock.Quantity);
        }

        // -------------------- AdjustRawMaterialStock --------------------

        [Fact]
        public async Task AdjustRawMaterialStock_ReturnsSuccess_WhenIncreasingStock()
        {
            var rawMaterial = new RawMaterial { ID = 1, IsActive = true };
            var stock = new Stock
            {
                RawMaterialID = 1,
                Quantity = 10,
                WarehouseID = 2
            };

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(rawMaterial));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.Add(A<StockMovement>._))
                .Returns(Task.FromResult(new StockMovement()));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AdjustRawMaterialStock(1, 5, true, "Correction");

            Assert.True(result.Succeeded);
            Assert.Equal(15, stock.Quantity);
        }

        [Fact]
        public async Task AdjustRawMaterialStock_ReturnsFailure_WhenRawMaterialDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.AdjustRawMaterialStock(1, 5, true, "Correction");

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AdjustRawMaterialStock_ReturnsFailure_WhenStockDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(new RawMaterial { ID = 1 }));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.AdjustRawMaterialStock(1, 5, true, "Correction");

            Assert.False(result.Succeeded);
        }

        // -------------------- CheckMaterialAvailability --------------------

        [Fact]
        public async Task CheckMaterialAvailability_ReturnsFailure_WhenProductionOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult<ProductionOrder>(null!));

            var result = await _service.CheckMaterialAvailability(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CheckMaterialAvailability_ReturnsFailure_WhenProductDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 10,
                    Quantity = 5
                }));

            A.CallTo(() => _unitOfWork.Products.Get(10))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.CheckMaterialAvailability(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CheckMaterialAvailability_ReturnsFailure_WhenBOMDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(new ProductionOrder
                {
                    ID = 1,
                    ProductID = 10,
                    Quantity = 5
                }));

            A.CallTo(() => _unitOfWork.Products.Get(10))
                .Returns(Task.FromResult(new Product { ID = 10 }));

            A.CallTo(() => _unitOfWork.BillOfMaterials.GetByPredicate(
                A<Expression<Func<BillOfMaterial, bool>>>._,
                nameof(Dependencies.BillOfMaterialItems)))
                .Returns(Task.FromResult<BillOfMaterial>(null!));

            var result = await _service.CheckMaterialAvailability(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CheckMaterialAvailability_ReturnsSuccess_WhenRequiredMaterialsAreAvailable()
        {
            var productionOrder = new ProductionOrder
            {
                ID = 1,
                ProductID = 10,
                Quantity = 5
            };

            var bom = new BillOfMaterial
            {
                ProductID = 10,
                BillOfMaterialItems = new List<BillOfMaterialItem>
                {
                    new()
                    {
                        RawMaterialID = 20,
                        Quantity = 2
                    }
                }
            };

            var stock = new Stock
            {
                RawMaterialID = 20,
                Quantity = 20,
                ReservedQuantity = 5
            };

            A.CallTo(() => _unitOfWork.ProductionOrders.Get(1))
                .Returns(Task.FromResult(productionOrder));

            A.CallTo(() => _unitOfWork.Products.Get(10))
                .Returns(Task.FromResult(new Product { ID = 10 }));

            A.CallTo(() => _unitOfWork.BillOfMaterials.GetByPredicate(
                A<Expression<Func<BillOfMaterial, bool>>>._,
                nameof(Dependencies.BillOfMaterialItems)))
                .Returns(Task.FromResult(bom));

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                A<Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            var result = await _service.CheckMaterialAvailability(1);

            Assert.True(result.Succeeded);
        }
    }
}
