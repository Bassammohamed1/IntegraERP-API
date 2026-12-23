
using Xunit;
using FakeItEasy;
using ApplicationLayer.Services;
using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class BOMsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly BOMsService _service;

        public BOMsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new BOMsService(_unitOfWork);
        }

        private static CreateBillOfMaterialDTO CreateDTO()
        {
            return new CreateBillOfMaterialDTO
            {
                Quantity = 10,
                Version = 1,
                IsActive = true,
                ProductID = 1
            };
        }

        // ---------------- GET BY ID ----------------

        [Fact]
        public async Task GetByID_BOMExists_ReturnsBOM()
        {
            var bom = new BillOfMaterial { ID = 1, ProductID = 1 };

            A.CallTo(() => _unitOfWork.BillOfMaterials.Get(1))
                .Returns(Task.FromResult(bom));

            var result = await _service.GetByID(1);

            Assert.Equal(bom, result);
        }

        [Fact]
        public async Task GetByID_BOMDoesNotExist_ReturnsNull()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Get(1))
                .Returns(Task.FromResult<BillOfMaterial>(null));

            var result = await _service.GetByID(1);

            Assert.Null(result);
        }

        // ---------------- GET ALL ----------------

        [Fact]
        public async Task GetAll_BOMsExist_ReturnsBOMs()
        {
            var boms = new List<BillOfMaterial>
            {
                new() { ID = 1, ProductID = 1 },
                new() { ID = 2, ProductID = 2 }
            };

            A.CallTo(() => _unitOfWork.BillOfMaterials.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterial>>(boms));

            var result = await _service.GetAll(1, 10);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAll_NoBOMs_ReturnsEmptyCollection()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterial>>(
                    new List<BillOfMaterial>()));

            var result = await _service.GetAll(1, 10);

            Assert.Empty(result);
        }

        // ---------------- ADD SINGLE BOM ----------------

        [Fact]
        public async Task AddBillOfMaterial_ValidData_ReturnsSuccess()
        {
            var bom = new BillOfMaterial
            {
                ID = 1,
                ProductID = 1,
                Quantity = 10,
                Version = 1,
                IsActive = true
            };

            A.CallTo(() => _unitOfWork.BillOfMaterials.Add(
                A<BillOfMaterial>._))
                .Returns(Task.FromResult(bom));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddBillOfMaterial(CreateDTO());

            Assert.True(result.Succeeded);
            Assert.Equal(bom, result.Model);

            A.CallTo(() => _unitOfWork.Commit())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task AddBillOfMaterial_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Add(
                A<BillOfMaterial>._))
                .Returns(Task.FromResult<BillOfMaterial>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddBillOfMaterial(CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding bill of material.",
                result.Error);
        }

        // ---------------- ADD MULTIPLE BOMs ----------------

        [Fact]
        public async Task AddBillOfMaterials_ValidData_ReturnsSuccess()
        {
            var boms = new List<BillOfMaterial>
            {
                new() { ID = 1, ProductID = 1 },
                new() { ID = 2, ProductID = 2 }
            };

            A.CallTo(() => _unitOfWork.BillOfMaterials.Add(
                A<IEnumerable<BillOfMaterial>>._))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterial>>(boms));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(2));

            var result = await _service.AddBillOfMaterials(
                new List<CreateBillOfMaterialDTO>
                {
                    CreateDTO(),
                    CreateDTO()
                });

            Assert.True(result.Succeeded);
            Assert.Equal(boms, result.Model);
        }

        [Fact]
        public async Task AddBillOfMaterials_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Add(
                A<IEnumerable<BillOfMaterial>>._))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterial>>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddBillOfMaterials(
                new List<CreateBillOfMaterialDTO> { CreateDTO() });

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding bill of materials.",
                result.Error);
        }

        // ---------------- UPDATE BOM ----------------

        [Fact]
        public async Task UpdateBillOfMaterial_ValidData_ReturnsSuccess()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Update(
                A<BillOfMaterial>._))
                .ReturnsLazily((BillOfMaterial bom) => bom);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateBillOfMaterial(1, CreateDTO());

            Assert.True(result.Succeeded);

            A.CallTo(() => _unitOfWork.BillOfMaterials.Update(
                A<BillOfMaterial>.That.Matches(b =>
                    b.ID == 1 &&
                    b.ProductID == 1 &&
                    b.Quantity == 10 &&
                    b.Version == 1 &&
                    b.IsActive)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task UpdateBillOfMaterial_FailedToUpdate_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Update(
                A<BillOfMaterial>._))
                .Returns((BillOfMaterial)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.UpdateBillOfMaterial(1, CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while updating bill of material.",
                result.Error);
        }

        // ---------------- DELETE BOM ----------------

        [Fact]
        public async Task DeleteBillOfMaterial_BOMDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterials.Get(1))
                .Returns(Task.FromResult<BillOfMaterial>(null));

            var result = await _service.DeleteBillOfMaterial(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "No bill of material exist with id: 1.",
                result.Error);

            A.CallTo(() => _unitOfWork.Commit())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteBillOfMaterial_BOMExists_ReturnsSuccess()
        {
            var bom = new BillOfMaterial { ID = 1, ProductID = 1 };

            A.CallTo(() => _unitOfWork.BillOfMaterials.Get(1))
                .Returns(Task.FromResult(bom));

            A.CallTo(() => _unitOfWork.BillOfMaterials.Delete(bom))
                .Returns(bom);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteBillOfMaterial(1);

            Assert.True(result.Succeeded);
            Assert.Equal(bom, result.Model);
        }

        [Fact]
        public async Task DeleteBillOfMaterial_FailedToDelete_ReturnsFailure()
        {
            var bom = new BillOfMaterial { ID = 1, ProductID = 1 };

            A.CallTo(() => _unitOfWork.BillOfMaterials.Get(1))
                .Returns(Task.FromResult(bom));

            A.CallTo(() => _unitOfWork.BillOfMaterials.Delete(bom))
                .Returns((BillOfMaterial)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.DeleteBillOfMaterial(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while deleting.",
                result.Error);
        }
    }
}
