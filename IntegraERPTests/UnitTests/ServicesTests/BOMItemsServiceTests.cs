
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
    public class BOMItemsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly BOMItemsService _service;

        public BOMItemsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _service = new BOMItemsService(_unitOfWork);
        }

        private static CreateBillOfMaterialItemDTO CreateDTO()
        {
            return new CreateBillOfMaterialItemDTO
            {
                Quantity = 20,
                BillOfMaterialID = 1,
                RawMaterialID = 2
            };
        }

        // ---------------- GET BY ID ----------------

        [Fact]
        public async Task GetByID_ItemExists_ReturnsItem()
        {
            var item = new BillOfMaterialItem { ID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Get(1))
                .Returns(Task.FromResult(item));

            var result = await _service.GetByID(1);

            Assert.Equal(item, result);
        }

        [Fact]
        public async Task GetByID_ItemDoesNotExist_ReturnsNull()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Get(1))
                .Returns(Task.FromResult<BillOfMaterialItem>(null));

            var result = await _service.GetByID(1);

            Assert.Null(result);
        }

        // ---------------- GET ALL ----------------

        [Fact]
        public async Task GetAll_ItemsExist_ReturnsItems()
        {
            var items = new List<BillOfMaterialItem>
            {
                new() { ID = 1, Quantity = 20 },
                new() { ID = 2, Quantity = 10 }
            };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterialItem>>(items));

            var result = await _service.GetAll(1, 10);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAll_NoItems_ReturnsEmptyCollection()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterialItem>>(
                    new List<BillOfMaterialItem>()));

            var result = await _service.GetAll(1, 10);

            Assert.Empty(result);
        }

        // ---------------- ADD SINGLE ITEM ----------------

        [Fact]
        public async Task AddBillOfMaterialItem_ValidData_ReturnsSuccess()
        {
            var item = new BillOfMaterialItem
            {
                ID = 1,
                Quantity = 20,
                BillOfMaterialID = 1,
                RawMaterialID = 2
            };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Add(
                A<BillOfMaterialItem>._))
                .Returns(Task.FromResult(item));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddBillOfMaterialItem(CreateDTO());

            Assert.True(result.Succeeded);
            Assert.Equal(item, result.Model);

            A.CallTo(() => _unitOfWork.Commit())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task AddBillOfMaterialItem_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Add(
                A<BillOfMaterialItem>._))
                .Returns(Task.FromResult<BillOfMaterialItem>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddBillOfMaterialItem(CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding bill of material item.",
                result.Error);
        }

        // ---------------- ADD MULTIPLE ITEMS ----------------

        [Fact]
        public async Task AddBillOfMaterialItems_ValidData_ReturnsSuccess()
        {
            var items = new List<BillOfMaterialItem>
            {
                new() { ID = 1, Quantity = 20 },
                new() { ID = 2, Quantity = 10 }
            };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Add(
                A<IEnumerable<BillOfMaterialItem>>._))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterialItem>>(items));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(2));

            var result = await _service.AddBillOfMaterialItems(
                new List<CreateBillOfMaterialItemDTO>
                {
                    CreateDTO(),
                    CreateDTO()
                });

            Assert.True(result.Succeeded);
            Assert.Equal(items, result.Model);
        }

        [Fact]
        public async Task AddBillOfMaterialItems_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Add(
                A<IEnumerable<BillOfMaterialItem>>._))
                .Returns(Task.FromResult<IEnumerable<BillOfMaterialItem>>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddBillOfMaterialItems(
                new List<CreateBillOfMaterialItemDTO> { CreateDTO() });

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding bill of material items.",
                result.Error);
        }

        // ---------------- UPDATE ITEM ----------------

        [Fact]
        public async Task UpdateBillOfMaterialItem_ValidData_ReturnsSuccess()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Update(
                A<BillOfMaterialItem>._))
                .ReturnsLazily((BillOfMaterialItem item) => item);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateBillOfMaterialItem(1, CreateDTO());

            Assert.True(result.Succeeded);

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Update(
                A<BillOfMaterialItem>.That.Matches(item =>
                    item.ID == 1 &&
                    item.Quantity == 20 &&
                    item.BillOfMaterialID == 1 &&
                    item.RawMaterialID == 2)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task UpdateBillOfMaterialItem_FailedToUpdate_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Update(
                A<BillOfMaterialItem>._))
                .Returns((BillOfMaterialItem)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.UpdateBillOfMaterialItem(1, CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while updating bill of material item.",
                result.Error);
        }

        // ---------------- DELETE ITEM ----------------

        [Fact]
        public async Task DeleteBillOfMaterialItem_ItemDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Get(1))
                .Returns(Task.FromResult<BillOfMaterialItem>(null));

            var result = await _service.DeleteBillOfMaterialItem(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "No bill of material item exist with id: 1.",
                result.Error);

            A.CallTo(() => _unitOfWork.Commit())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteBillOfMaterialItem_ItemExists_ReturnsSuccess()
        {
            var item = new BillOfMaterialItem { ID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Get(1))
                .Returns(Task.FromResult(item));

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Delete(item))
                .Returns(item);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteBillOfMaterialItem(1);

            Assert.True(result.Succeeded);
            Assert.Equal(item, result.Model);
        }

        [Fact]
        public async Task DeleteBillOfMaterialItem_FailedToDelete_ReturnsFailure()
        {
            var item = new BillOfMaterialItem { ID = 1, Quantity = 20 };

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Get(1))
                .Returns(Task.FromResult(item));

            A.CallTo(() => _unitOfWork.BillOfMaterialItems.Delete(item))
                .Returns((BillOfMaterialItem)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.DeleteBillOfMaterialItem(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while deleting bill of material item.",
                result.Error);
        }
    }
}
