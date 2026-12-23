
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class SuppliersServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly SuppliersService _service;

        public SuppliersServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new SuppliersService(_unitOfWork);
        }

        [Fact]
        public async Task GetByID_ReturnsSupplier()
        {
            var supplier = new Supplier { ID = 1, Name = "Supplier 1" };

            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(supplier));

            var result = await _service.GetByID(1);

            Assert.Equal(supplier, result);
        }

        [Fact]
        public async Task GetByName_ReturnsSupplier()
        {
            var supplier = new Supplier { ID = 1, Name = "Supplier 1" };

            A.CallTo(() => _unitOfWork.Suppliers.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Supplier, bool>>>._))
                .Returns(Task.FromResult(supplier));

            var result = await _service.GetByName("Supplier 1");

            Assert.Equal(supplier, result);
        }

        [Fact]
        public async Task GetAll_ReturnsSuppliers()
        {
            var suppliers = new List<Supplier>
            {
                new() { ID = 1, Name = "Supplier 1" },
                new() { ID = 2, Name = "Supplier 2" }
            };

            A.CallTo(() => _unitOfWork.Suppliers.GetAll(
                    1, 10, A<IEnumerable<Filter>>._, "Name", "asc"))
                .Returns(Task.FromResult<IEnumerable<Supplier>>(suppliers));

            var result = await _service.GetAll(1, 10, new List<Filter>(), "Name", "asc");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task AddSupplier_Success_ReturnsAddedSupplier()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Add(A<Supplier>._))
                .ReturnsLazily((Supplier supplier) => Task.FromResult(supplier));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateSupplierDTO
            {
                Name = "Supplier 1",
                Address = "Cairo",
                Email = "supplier@test.com",
                Phone = "123456",
                IsActive = true
            };

            var result = await _service.AddSupplier(dto);

            Assert.True(result.Succeeded);
            var added = Assert.IsType<Supplier>(result.Model);
            Assert.Equal(dto.Name, added.Name);
            Assert.Equal(dto.Email, added.Email);
            Assert.Equal(dto.Phone, added.Phone);
        }

        [Fact]
        public async Task AddSupplier_AddFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Add(A<Supplier>._))
                .Returns(Task.FromResult<Supplier>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.AddSupplier(new CreateSupplierDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddSupplier_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Add(A<Supplier>._))
                .ReturnsLazily((Supplier supplier) => Task.FromResult(supplier));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddSupplier(new CreateSupplierDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddSuppliers_Success_ReturnsAddedSuppliers()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Add(A<IEnumerable<Supplier>>._))
                .ReturnsLazily((IEnumerable<Supplier> suppliers) =>
                    Task.FromResult(suppliers));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var data = new List<CreateSupplierDTO>
            {
                new() { Name = "Supplier 1" },
                new() { Name = "Supplier 2" }
            };

            var result = await _service.AddSuppliers(data);

            Assert.True(result.Succeeded);
            Assert.Equal(2, ((IEnumerable<Supplier>)result.Model!).Count());
        }

        [Fact]
        public async Task AddSuppliers_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Add(A<IEnumerable<Supplier>>._))
                .ReturnsLazily((IEnumerable<Supplier> suppliers) =>
                    Task.FromResult(suppliers));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddSuppliers(new List<CreateSupplierDTO>());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateSupplier_Success_ReturnsUpdatedSupplier()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Update(A<Supplier>._))
                .ReturnsLazily((Supplier supplier) => supplier);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateSupplierDTO
            {
                Name = "Updated Supplier",
                Address = "Giza",
                Email = "updated@test.com",
                Phone = "987654",
                IsActive = true
            };

            var result = await _service.UpdateSupplier(1, dto);

            Assert.True(result.Succeeded);
            var updated = Assert.IsType<Supplier>(result.Model);
            Assert.Equal(1, updated.ID);
            Assert.Equal(dto.Name, updated.Name);
        }

        [Fact]
        public async Task UpdateSupplier_UpdateFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Update(A<Supplier>._))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.UpdateSupplier(1, new CreateSupplierDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateSupplier_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Update(A<Supplier>._))
                .ReturnsLazily((Supplier supplier) => supplier);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.UpdateSupplier(1, new CreateSupplierDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteSupplier_DoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult<Supplier>(null!));

            var result = await _service.DeleteSupplier(1);

            Assert.False(result.Succeeded);
            A.CallTo(() => _unitOfWork.Commit()).MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteSupplier_Success_ReturnsDeletedSupplier()
        {
            var supplier = new Supplier { ID = 1 };

            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(supplier));

            A.CallTo(() => _unitOfWork.Suppliers.Delete(supplier))
                .Returns(supplier);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteSupplier(1);

            Assert.True(result.Succeeded);
            Assert.Equal(supplier, result.Model);
        }

        [Fact]
        public async Task DeleteSupplier_DeleteFails_ReturnsFailure()
        {
            var supplier = new Supplier { ID = 1 };

            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(supplier));

            A.CallTo(() => _unitOfWork.Suppliers.Delete(supplier))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteSupplier(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteSupplier_CommitFails_ReturnsFailure()
        {
            var supplier = new Supplier { ID = 1 };

            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(supplier));

            A.CallTo(() => _unitOfWork.Suppliers.Delete(supplier))
                .Returns(supplier);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.DeleteSupplier(1);

            Assert.False(result.Succeeded);
        }
    }
}
