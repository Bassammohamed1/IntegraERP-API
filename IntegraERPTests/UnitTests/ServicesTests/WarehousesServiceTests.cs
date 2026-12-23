
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class WarehousesServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly WarehousesService _service;

        public WarehousesServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new WarehousesService(_unitOfWork);
        }

        [Fact]
        public async Task GetByID_ReturnsWarehouse()
        {
            var warehouse = new Warehouse { ID = 1, Name = "Main Warehouse" };

            A.CallTo(() => _unitOfWork.Warehouses.Get(1))
                .Returns(Task.FromResult(warehouse));

            var result = await _service.GetByID(1);

            Assert.Equal(warehouse, result);
        }

        [Fact]
        public async Task GetByName_ReturnsWarehouse()
        {
            var warehouse = new Warehouse { ID = 1, Name = "Main Warehouse" };

            A.CallTo(() => _unitOfWork.Warehouses.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Warehouse, bool>>>._))
                .Returns(Task.FromResult(warehouse));

            var result = await _service.GetByName("Main Warehouse");

            Assert.Equal(warehouse, result);
        }

        [Fact]
        public async Task GetAll_ReturnsWarehouses()
        {
            var warehouses = new List<Warehouse>
            {
                new() { ID = 1, Name = "Main Warehouse" },
                new() { ID = 2, Name = "Secondary Warehouse" }
            };

            A.CallTo(() => _unitOfWork.Warehouses.GetAll(
                    1, 10, A<IEnumerable<DomainLayer.Statics.FilteringAndSorting.Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Warehouse>>(warehouses));

            var result = await _service.GetAll(1, 10);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task AddWarehouse_Success_ReturnsAddedWarehouse()
        {
            Warehouse? addedWarehouse = null;

            A.CallTo(() => _unitOfWork.Warehouses.Add(A<Warehouse>._))
                .ReturnsLazily((Warehouse warehouse) =>
                {
                    addedWarehouse = warehouse;
                    return Task.FromResult(warehouse);
                });

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var dto = new CreateWarehouseDTO
            {
                Name = "Main Warehouse",
                Address = "Cairo",
                IsActive = true
            };

            var result = await _service.AddWarehouse(dto);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal("Main Warehouse", addedWarehouse!.Name);
            Assert.Equal("Cairo", addedWarehouse.Address);
            Assert.True(addedWarehouse.IsActive);
        }

        [Fact]
        public async Task AddWarehouse_AddFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Add(A<Warehouse>._))
                .Returns(Task.FromResult<Warehouse>(null!));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddWarehouse(new CreateWarehouseDTO());

            Assert.False(result.Succeeded);
            Assert.Equal("Something went wrong while adding warehouse.", result.Error);
        }

        [Fact]
        public async Task AddWarehouse_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Add(A<Warehouse>._))
                .ReturnsLazily((Warehouse warehouse) => Task.FromResult(warehouse));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddWarehouse(new CreateWarehouseDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddWarehouses_Success_ReturnsAddedWarehouses()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Add(A<IEnumerable<Warehouse>>._))
                .ReturnsLazily((IEnumerable<Warehouse> warehouses) =>
                    Task.FromResult(warehouses));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var data = new List<CreateWarehouseDTO>
            {
                new() { Name = "Warehouse 1", Address = "Cairo", IsActive = true },
                new() { Name = "Warehouse 2", Address = "Giza", IsActive = true }
            };

            var result = await _service.AddWarehouses(data);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal(2, ((IEnumerable<Warehouse>)result.Model!).Count());
        }

        [Fact]
        public async Task AddWarehouses_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Add(A<IEnumerable<Warehouse>>._))
                .ReturnsLazily((IEnumerable<Warehouse> warehouses) =>
                    Task.FromResult(warehouses));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddWarehouses(
                new List<CreateWarehouseDTO>());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateWarehouse_Success_ReturnsUpdatedWarehouse()
        {
            Warehouse? updatedWarehouse = null;

            A.CallTo(() => _unitOfWork.Warehouses.Update(A<Warehouse>._))
                .ReturnsLazily((Warehouse warehouse) =>
                {
                    updatedWarehouse = warehouse;
                    return warehouse;
                });

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var dto = new CreateWarehouseDTO
            {
                Name = "Updated Warehouse",
                Address = "Alexandria",
                IsActive = true
            };

            var result = await _service.UpdateWarehouse(1, dto);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal(1, updatedWarehouse!.ID);
            Assert.Equal("Updated Warehouse", updatedWarehouse.Name);
            Assert.Equal("Alexandria", updatedWarehouse.Address);
        }

        [Fact]
        public async Task UpdateWarehouse_UpdateFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Update(A<Warehouse>._))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateWarehouse(
                1, new CreateWarehouseDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateWarehouse_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Update(A<Warehouse>._))
                .ReturnsLazily((Warehouse warehouse) => warehouse);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.UpdateWarehouse(
                1, new CreateWarehouseDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteWarehouse_DoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Warehouses.Get(1))
                .Returns(Task.FromResult<Warehouse>(null!));

            var result = await _service.DeleteWarehouse(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No warehouse exist with id: 1.", result.Error);

            A.CallTo(() => _unitOfWork.Commit())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteWarehouse_Success_ReturnsDeletedWarehouse()
        {
            var warehouse = new Warehouse { ID = 1, Name = "Main Warehouse" };

            A.CallTo(() => _unitOfWork.Warehouses.Get(1))
                .Returns(Task.FromResult(warehouse));

            A.CallTo(() => _unitOfWork.Warehouses.Delete(warehouse))
                .Returns(warehouse);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteWarehouse(1);

            Assert.True(result.Succeeded);
            Assert.Equal(warehouse, result.Model);
        }

        [Fact]
        public async Task DeleteWarehouse_DeleteFails_ReturnsFailure()
        {
            var warehouse = new Warehouse { ID = 1 };

            A.CallTo(() => _unitOfWork.Warehouses.Get(1))
                .Returns(Task.FromResult(warehouse));

            A.CallTo(() => _unitOfWork.Warehouses.Delete(warehouse))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteWarehouse(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteWarehouse_CommitFails_ReturnsFailure()
        {
            var warehouse = new Warehouse { ID = 1 };

            A.CallTo(() => _unitOfWork.Warehouses.Get(1))
                .Returns(Task.FromResult(warehouse));

            A.CallTo(() => _unitOfWork.Warehouses.Delete(warehouse))
                .Returns(warehouse);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.DeleteWarehouse(1);

            Assert.False(result.Succeeded);
        }
    }
}
