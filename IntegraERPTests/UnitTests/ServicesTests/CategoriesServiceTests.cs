
using ApplicationLayer.Helpers;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using FakeItEasy;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class CategoriesServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CategoriesService _service;

        public CategoriesServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new CategoriesService(_unitOfWork);
        }

        private static CreateCategoryDTO CreateDTO() => new()
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        [Fact]
        public async Task GetByID_ShouldReturnCategory_WhenExists()
        {
            // Arrange
            var category = new Category { ID = 1, Name = "Electronics" };

            A.CallTo(() => _unitOfWork.Categories.Get(1))
                .Returns(Task.FromResult(category));

            // Act
            var result = await _service.GetByID(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.ID);
            Assert.Equal("Electronics", result.Name);
        }

        [Fact]
        public async Task GetByID_ShouldReturnNull_WhenNotFound()
        {
            A.CallTo(() => _unitOfWork.Categories.Get(1))
                .Returns(Task.FromResult<Category>(null!));

            var result = await _service.GetByID(1);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByName_ShouldReturnCategory_WhenExists()
        {
            var category = new Category { ID = 1, Name = "Electronics" };

            A.CallTo(() => _unitOfWork.Categories.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Category, bool>>>._))
                .Returns(Task.FromResult(category));

            var result = await _service.GetByName("Electronics");

            Assert.NotNull(result);
            Assert.Equal("Electronics", result.Name);
        }

        [Fact]
        public async Task GetByName_ShouldReturnNull_WhenNotFound()
        {
            A.CallTo(() => _unitOfWork.Categories.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Category, bool>>>._))
                .Returns(Task.FromResult<Category>(null!));

            var result = await _service.GetByName("Unknown");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAll_ShouldReturnCategories()
        {
            var categories = new List<Category>
            {
                new() { ID = 1, Name = "Electronics" },
                new() { ID = 2, Name = "Furniture" }
            };

            A.CallTo(() => _unitOfWork.Categories.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Category>>(categories));

            var result = await _service.GetAll(1, 10);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAll_ShouldReturnEmptyCollection_WhenNoCategoriesExist()
        {
            A.CallTo(() => _unitOfWork.Categories.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Category>>(
                    new List<Category>()));

            var result = await _service.GetAll(1, 10);

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddCategory_ShouldSucceed_WhenCategoryAddedAndCommitted()
        {
            var dto = CreateDTO();
            var category = new Category
            {
                ID = 1,
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            A.CallTo(() => _unitOfWork.Categories.Add(
                A<Category>.That.Matches(x =>
                    x.Name == dto.Name &&
                    x.Description == dto.Description &&
                    x.IsActive == dto.IsActive)))
                .Returns(Task.FromResult(category));

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.AddCategory(dto);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.IsType<Category>(result.Model);
        }

        [Fact]
        public async Task AddCategory_ShouldFail_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Categories.Add(A<Category>._))
                .Returns(Task.FromResult(new Category()));

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(0));

            var result = await _service.AddCategory(CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding category.",
                result.Error);
        }

        [Fact]
        public async Task AddCategories_ShouldSucceed_WhenCategoriesAddedAndCommitted()
        {
            var dtos = new List<CreateCategoryDTO>
            {
                CreateDTO(),
                new()
                {
                    Name = "Furniture",
                    Description = "Furniture products",
                    IsActive = true
                }
            };

            var categories = dtos.Select(x => new Category
            {
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive
            }).ToList();

            A.CallTo(() => _unitOfWork.Categories.Add(
                A<IEnumerable<Category>>._))
                .Returns(Task.FromResult<IEnumerable<Category>>(categories));

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.AddCategories(dtos);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal(2, ((IEnumerable<Category>)result.Model!).Count());
        }

        [Fact]
        public async Task AddCategories_ShouldFail_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Categories.Add(
                A<IEnumerable<Category>>._))
                .Returns(Task.FromResult<IEnumerable<Category>>(
                    new List<Category>()));

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(0));

            var result = await _service.AddCategories(
                new List<CreateCategoryDTO> { CreateDTO() });

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding categories.",
                result.Error);
        }

        [Fact]
        public async Task UpdateCategory_ShouldSucceed_WhenUpdatedAndCommitted()
        {
            var dto = CreateDTO();

            A.CallTo(() => _unitOfWork.Categories.Update(
                A<Category>.That.Matches(x =>
                    x.ID == 1 &&
                    x.Name == dto.Name &&
                    x.Description == dto.Description &&
                    x.IsActive == dto.IsActive)))
                .ReturnsLazily((Category category) => category);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.UpdateCategory(1, dto);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal(1, ((Category)result.Model!).ID);
        }

        [Fact]
        public async Task UpdateCategory_ShouldFail_WhenCommitFails()
        {
            A.CallTo(() => _unitOfWork.Categories.Update(A<Category>._))
                .ReturnsLazily((Category category) => category);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(0));

            var result = await _service.UpdateCategory(1, CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while updating category.",
                result.Error);
        }

        [Fact]
        public async Task DeleteCategory_ShouldFail_WhenCategoryNotFound()
        {
            A.CallTo(() => _unitOfWork.Categories.Get(1))
                .Returns(Task.FromResult<Category>(null!));

            var result = await _service.DeleteCategory(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No category exist with id: 1.", result.Error);

            A.CallTo(() => _unitOfWork.Commit())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteCategory_ShouldSucceed_WhenDeletedAndCommitted()
        {
            var category = new Category { ID = 1, Name = "Electronics" };

            A.CallTo(() => _unitOfWork.Categories.Get(1))
                .Returns(Task.FromResult(category));

            A.CallTo(() => _unitOfWork.Categories.Delete(category))
                .Returns(category);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.DeleteCategory(1);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
            Assert.Equal(1, ((Category)result.Model!).ID);
        }

        [Fact]
        public async Task DeleteCategory_ShouldFail_WhenCommitFails()
        {
            var category = new Category { ID = 1, Name = "Electronics" };

            A.CallTo(() => _unitOfWork.Categories.Get(1))
                .Returns(Task.FromResult(category));

            A.CallTo(() => _unitOfWork.Categories.Delete(category))
                .Returns(category);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(0));

            var result = await _service.DeleteCategory(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while deleting category.",
                result.Error);
        }
    }
}
