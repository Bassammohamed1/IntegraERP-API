
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class ProductsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ProductsService _service;

        public ProductsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new ProductsService(_unitOfWork);
        }

        [Fact]
        public async Task GetByID_ReturnsProduct()
        {
            var product = new Product { ID = 1, Name = "Table" };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            var result = await _service.GetByID(1);

            Assert.Equal(product, result);
        }

        [Fact]
        public async Task GetByName_ReturnsProduct()
        {
            var product = new Product { ID = 1, Name = "Table" };

            A.CallTo(() => _unitOfWork.Products.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<Product, bool>>>._))
                .Returns(Task.FromResult(product));

            var result = await _service.GetByName("Table");

            Assert.Equal(product, result);
        }

        [Fact]
        public async Task GetAll_ReturnsProducts()
        {
            var products = new List<Product>
            {
                new() { ID = 1, Name = "Table" },
                new() { ID = 2, Name = "Chair" }
            };

            A.CallTo(() => _unitOfWork.Products.GetAll(
                    1, 10, A<IEnumerable<Filter>>._, "Name", "asc"))
                .Returns(Task.FromResult<IEnumerable<Product>>(products));

            var result = await _service.GetAll(
                1, 10, new List<Filter>(), "Name", "asc");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task AddProduct_Success_ReturnsAddedProduct()
        {
            A.CallTo(() => _unitOfWork.Products.Add(A<Product>._))
                .ReturnsLazily((Product product) => Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateProductDTO
            {
                Name = "Table",
                Description = "Wooden table",
                IsActive = true,
                CategoryID = 1,
                SellingPrice = 500,
                CostPrice = 300
            };

            var result = await _service.AddProduct(dto);

            Assert.True(result.Succeeded);

            var added = Assert.IsType<Product>(result.Model);
            Assert.Equal(dto.Name, added.Name);
            Assert.Equal(dto.Description, added.Description);
            Assert.Equal(dto.CategoryID, added.CategoryID);
            Assert.Equal(dto.SellingPrice, added.SellingPrice);
            Assert.Equal(dto.CostPrice, added.CostPrice);
        }

        [Fact]
        public async Task AddProduct_AddFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Add(A<Product>._))
                .Returns(Task.FromResult<Product>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.AddProduct(new CreateProductDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddProduct_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Add(A<Product>._))
                .ReturnsLazily((Product product) => Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddProduct(new CreateProductDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddProducts_Success_ReturnsAddedProducts()
        {
            A.CallTo(() => _unitOfWork.Products.Add(A<IEnumerable<Product>>._))
                .ReturnsLazily((IEnumerable<Product> products) =>
                    Task.FromResult(products));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var data = new List<CreateProductDTO>
            {
                new() { Name = "Table" },
                new() { Name = "Chair" }
            };

            var result = await _service.AddProducts(data);

            Assert.True(result.Succeeded);
            Assert.Equal(2, ((IEnumerable<Product>)result.Model!).Count());
        }

        [Fact]
        public async Task AddProducts_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Add(A<IEnumerable<Product>>._))
                .ReturnsLazily((IEnumerable<Product> products) =>
                    Task.FromResult(products));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddProducts(
                new List<CreateProductDTO>());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateProduct_Success_ReturnsUpdatedProduct()
        {
            A.CallTo(() => _unitOfWork.Products.Update(A<Product>._))
                .ReturnsLazily((Product product) => product);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateProductDTO
            {
                Name = "Updated Table",
                Description = "Updated description",
                IsActive = true,
                CategoryID = 2,
                SellingPrice = 700,
                CostPrice = 400
            };

            var result = await _service.UpdateProduct(1, dto);

            Assert.True(result.Succeeded);

            var updated = Assert.IsType<Product>(result.Model);
            Assert.Equal(1, updated.ID);
            Assert.Equal(dto.Name, updated.Name);
            Assert.Equal(dto.SellingPrice, updated.SellingPrice);
            Assert.Equal(dto.CostPrice, updated.CostPrice);
        }

        [Fact]
        public async Task UpdateProduct_UpdateFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Update(A<Product>._))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.UpdateProduct(
                1, new CreateProductDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateProduct_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Update(A<Product>._))
                .ReturnsLazily((Product product) => product);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.UpdateProduct(
                1, new CreateProductDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteProduct_DoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult<Product>(null!));

            var result = await _service.DeleteProduct(1);

            Assert.False(result.Succeeded);
            A.CallTo(() => _unitOfWork.Commit()).MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteProduct_Success_ReturnsDeletedProduct()
        {
            var product = new Product { ID = 1, Name = "Table" };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Products.Delete(product))
                .Returns(product);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteProduct(1);

            Assert.True(result.Succeeded);
            Assert.Equal(product, result.Model);
        }

        [Fact]
        public async Task DeleteProduct_DeleteFails_ReturnsFailure()
        {
            var product = new Product { ID = 1 };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Products.Delete(product))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteProduct(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteProduct_CommitFails_ReturnsFailure()
        {
            var product = new Product { ID = 1 };

            A.CallTo(() => _unitOfWork.Products.Get(1))
                .Returns(Task.FromResult(product));

            A.CallTo(() => _unitOfWork.Products.Delete(product))
                .Returns(product);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.DeleteProduct(1);

            Assert.False(result.Succeeded);
        }
    }
}
