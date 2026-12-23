
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class RawMaterialsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly RawMaterialsService _service;

        public RawMaterialsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new RawMaterialsService(_unitOfWork);
        }

        [Fact]
        public async Task GetByID_ReturnsRawMaterial()
        {
            var material = new RawMaterial { ID = 1, Name = "Wood" };

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(material));

            var result = await _service.GetByID(1);

            Assert.Equal(material, result);
        }

        [Fact]
        public async Task GetByName_ReturnsRawMaterial()
        {
            var material = new RawMaterial { ID = 1, Name = "Wood" };

            A.CallTo(() => _unitOfWork.RawMaterials.GetByPredicate(
                    A<System.Linq.Expressions.Expression<Func<RawMaterial, bool>>>._))
                .Returns(Task.FromResult(material));

            var result = await _service.GetByName("Wood");

            Assert.Equal(material, result);
        }

        [Fact]
        public async Task GetAll_ReturnsRawMaterials()
        {
            var materials = new List<RawMaterial>
            {
                new() { ID = 1, Name = "Wood" },
                new() { ID = 2, Name = "Steel" }
            };

            A.CallTo(() => _unitOfWork.RawMaterials.GetAll(
                    1, 10, A<IEnumerable<Filter>>._, "Name", "asc"))
                .Returns(Task.FromResult<IEnumerable<RawMaterial>>(materials));

            var result = await _service.GetAll(
                1, 10, new List<Filter>(), "Name", "asc");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task AddRawMaterial_Success_ReturnsAddedMaterial()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Add(A<RawMaterial>._))
                .ReturnsLazily((RawMaterial material) => Task.FromResult(material));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateRawMaterialDTO
            {
                Name = "Wood",
                Description = "Oak wood",
                IsActive = true,
                CategoryID = 1,
                MinimumStockLevel = 10,
                PurchasePrice = 100
            };

            var result = await _service.AddRawMaterial(dto);

            Assert.True(result.Succeeded);

            var added = Assert.IsType<RawMaterial>(result.Model);
            Assert.Equal(dto.Name, added.Name);
            Assert.Equal(dto.Description, added.Description);
            Assert.Equal(dto.CategoryID, added.CategoryID);
            Assert.Equal(dto.MinimumStockLevel, added.MinimumStockLevel);
            Assert.Equal(dto.PurchasePrice, added.PurchasePrice);
        }

        [Fact]
        public async Task AddRawMaterial_AddFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Add(A<RawMaterial>._))
                .Returns(Task.FromResult<RawMaterial>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.AddRawMaterial(new CreateRawMaterialDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddRawMaterial_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Add(A<RawMaterial>._))
                .ReturnsLazily((RawMaterial material) => Task.FromResult(material));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddRawMaterial(new CreateRawMaterialDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddRawMaterials_Success_ReturnsAddedMaterials()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Add(A<IEnumerable<RawMaterial>>._))
                .ReturnsLazily((IEnumerable<RawMaterial> materials) =>
                    Task.FromResult(materials));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var data = new List<CreateRawMaterialDTO>
            {
                new() { Name = "Wood" },
                new() { Name = "Steel" }
            };

            var result = await _service.AddRawMaterials(data);

            Assert.True(result.Succeeded);
            Assert.Equal(2, ((IEnumerable<RawMaterial>)result.Model!).Count());
        }

        [Fact]
        public async Task AddRawMaterials_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Add(A<IEnumerable<RawMaterial>>._))
                .ReturnsLazily((IEnumerable<RawMaterial> materials) =>
                    Task.FromResult(materials));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.AddRawMaterials(
                new List<CreateRawMaterialDTO>());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateRawMaterial_Success_ReturnsUpdatedMaterial()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Update(A<RawMaterial>._))
                .ReturnsLazily((RawMaterial material) => material);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var dto = new CreateRawMaterialDTO
            {
                Name = "Updated Wood",
                Description = "Updated description",
                IsActive = true,
                CategoryID = 2,
                MinimumStockLevel = 20,
                PurchasePrice = 150
            };

            var result = await _service.UpdateRawMaterial(1, dto);

            Assert.True(result.Succeeded);

            var updated = Assert.IsType<RawMaterial>(result.Model);
            Assert.Equal(1, updated.ID);
            Assert.Equal(dto.Name, updated.Name);
            Assert.Equal(dto.CategoryID, updated.CategoryID);
        }

        [Fact]
        public async Task UpdateRawMaterial_UpdateFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Update(A<RawMaterial>._))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.UpdateRawMaterial(
                1, new CreateRawMaterialDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task UpdateRawMaterial_CommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Update(A<RawMaterial>._))
                .ReturnsLazily((RawMaterial material) => material);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.UpdateRawMaterial(
                1, new CreateRawMaterialDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteRawMaterial_DoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.DeleteRawMaterial(1);

            Assert.False(result.Succeeded);
            A.CallTo(() => _unitOfWork.Commit()).MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteRawMaterial_Success_ReturnsDeletedMaterial()
        {
            var material = new RawMaterial { ID = 1, Name = "Wood" };

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(material));

            A.CallTo(() => _unitOfWork.RawMaterials.Delete(material))
                .Returns(material);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteRawMaterial(1);

            Assert.True(result.Succeeded);
            Assert.Equal(material, result.Model);
        }

        [Fact]
        public async Task DeleteRawMaterial_DeleteFails_ReturnsFailure()
        {
            var material = new RawMaterial { ID = 1 };

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(material));

            A.CallTo(() => _unitOfWork.RawMaterials.Delete(material))
                .Returns(null!);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.DeleteRawMaterial(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task DeleteRawMaterial_CommitFails_ReturnsFailure()
        {
            var material = new RawMaterial { ID = 1 };

            A.CallTo(() => _unitOfWork.RawMaterials.Get(1))
                .Returns(Task.FromResult(material));

            A.CallTo(() => _unitOfWork.RawMaterials.Delete(material))
                .Returns(material);

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.DeleteRawMaterial(1);

            Assert.False(result.Succeeded);
        }
    }
}
