
using ApplicationLayer.Services;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class StockMovementsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly StockMovementsService _service;

        public StockMovementsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new StockMovementsService(_unitOfWork);
        }

        [Fact]
        public async Task GetAll_ReturnsStockMovements()
        {
            var movements = new List<StockMovement>
            {
                new() { ID = 1, Quantity = 10 },
                new() { ID = 2, Quantity = 20 }
            };

            A.CallTo(() => _unitOfWork.StockMovements.GetAll(
                    1, 10, A<IEnumerable<Filter>>._, "ID", "asc"))
                .Returns(Task.FromResult<IEnumerable<StockMovement>>(movements));

            var result = await _service.GetAll(
                1, 10, new List<Filter>(), "ID", "asc");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetProductStockMovements_NoStock_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.GetProductStockMovements(1);

            Assert.False(result.Succeeded);
            Assert.Contains("No stock available", result.Error);
        }

        [Fact]
        public async Task GetProductStockMovements_StockExists_ReturnsMovements()
        {
            var stock = new Stock { ProductID = 1 };

            var movements = new List<StockMovement>
            {
                new() { ID = 1, ProductID = 1, Quantity = 10 },
                new() { ID = 2, ProductID = 1, Quantity = 20 }
            };

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.GetAllByPredicate(
                    A<System.Linq.Expressions.Expression<Func<StockMovement, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<StockMovement>>(movements));

            var result = await _service.GetProductStockMovements(1);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);

            var model = Assert.IsAssignableFrom<IEnumerable<object>>(result.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public async Task GetRawMaterialStockMovements_NoStock_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult<Stock>(null!));

            var result = await _service.GetRawMaterialStockMovements(1);

            Assert.False(result.Succeeded);
            Assert.Contains("No stock available", result.Error);
        }

        [Fact]
        public async Task GetRawMaterialStockMovements_StockExists_ReturnsMovements()
        {
            var stock = new Stock { RawMaterialID = 1 };

            var movements = new List<StockMovement>
            {
                new() { ID = 1, RawMaterialID = 1, Quantity = 10 },
                new() { ID = 2, RawMaterialID = 1, Quantity = 15 }
            };

            A.CallTo(() => _unitOfWork.Stocks.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Stock, bool>>>._))
                .Returns(Task.FromResult(stock));

            A.CallTo(() => _unitOfWork.StockMovements.GetAllByPredicate(
                    A<System.Linq.Expressions.Expression<Func<StockMovement, bool>>>._))
                .Returns(Task.FromResult<IEnumerable<StockMovement>>(movements));

            var result = await _service.GetRawMaterialStockMovements(1);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);

            var model = Assert.IsAssignableFrom<IEnumerable<object>>(result.Model);
            Assert.Equal(2, model.Count());
        }
    }
}
