
using System.Linq.Expressions;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class PurchaseOrdersServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PurchaseOrdersService _service;

        public PurchaseOrdersServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();

            _service = new PurchaseOrdersService(
                _unitOfWork,
                A.Fake<ILogger<PurchaseOrdersService>>());
        }

        // -------------------- GetAll --------------------

        [Fact]
        public async Task GetAll_ReturnsPurchaseOrders()
        {
            var orders = new List<PurchaseOrder>
            {
                new() { ID = 1 },
                new() { ID = 2 }
            };

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<PurchaseOrder>>(orders));

            var result = await _service.GetAll(1, 10, null, null, null);

            Assert.Equal(2, result.Count());
        }

        // -------------------- CreatePurchaseOrder --------------------

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsFailure_WhenSupplierDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult<Supplier>(null!));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsFailure_WhenRawMaterialDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(new Supplier { ID = 1 }));

            A.CallTo(() => _unitOfWork.RawMaterials.Get(2))
                .Returns(Task.FromResult<RawMaterial>(null!));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsSuccess_WhenCreatingNewOrder()
        {
            var purchaseOrder = new PurchaseOrder
            {
                ID = 1,
                SupplierID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Pending
            };

            SetupSupplierAndRawMaterial();

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            A.CallTo(() => _unitOfWork.PurchaseOrders.Add(A<PurchaseOrder>._))
                .Returns(Task.FromResult(purchaseOrder));

            A.CallTo(() => _unitOfWork.PurchaseOrderItems.Add(A<PurchaseOrderItem>._))
                .Returns(Task.FromResult(new PurchaseOrderItem
                {
                    ID = 1,
                    Quantity = 10,
                    UnitPrice = 20
                }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsFailure_WhenAddingNewOrderFails()
        {
            SetupSupplierAndRawMaterial();

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            A.CallTo(() => _unitOfWork.PurchaseOrders.Add(A<PurchaseOrder>._))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsFailure_WhenAddingNewOrderItemFails()
        {
            SetupSupplierAndRawMaterial();

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            A.CallTo(() => _unitOfWork.PurchaseOrders.Add(A<PurchaseOrder>._))
                .Returns(Task.FromResult(new PurchaseOrder { ID = 1 }));

            A.CallTo(() => _unitOfWork.PurchaseOrderItems.Add(A<PurchaseOrderItem>._))
                .Returns(Task.FromResult<PurchaseOrderItem>(null!));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsSuccess_WhenAddingItemToExistingPendingOrder()
        {
            var existingOrder = new PurchaseOrder
            {
                ID = 1,
                SupplierID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Pending
            };

            SetupSupplierAndRawMaterial();

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult(existingOrder));

            A.CallTo(() => _unitOfWork.PurchaseOrderItems.Add(A<PurchaseOrderItem>._))
                .Returns(Task.FromResult(new PurchaseOrderItem
                {
                    ID = 1,
                    Quantity = 10,
                    UnitPrice = 20
                }));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.True(result.Succeeded);
            Assert.Equal(10, existingOrder.TotalQuantity);
        }

        [Fact]
        public async Task CreatePurchaseOrder_ReturnsFailure_WhenAddingItemToExistingOrderFails()
        {
            SetupSupplierAndRawMaterial();

            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult(new PurchaseOrder
                {
                    ID = 1,
                    PurchaseOrderStatus = PurchaseOrderStatus.Pending
                }));

            A.CallTo(() => _unitOfWork.PurchaseOrderItems.Add(A<PurchaseOrderItem>._))
                .Returns(Task.FromResult<PurchaseOrderItem>(null!));

            var result = await _service.CreatePurchaseOrder(CreateDTO());

            Assert.False(result.Succeeded);
        }

        // -------------------- ApprovePurchaseOrder --------------------

        [Fact]
        public async Task ApprovePurchaseOrder_ReturnsFailure_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            var result = await _service.ApprovePurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ApprovePurchaseOrder_ReturnsFailure_WhenOrderIsNotPending()
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(new PurchaseOrder
                {
                    ID = 1,
                    PurchaseOrderStatus = PurchaseOrderStatus.Approved
                }));

            var result = await _service.ApprovePurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task ApprovePurchaseOrder_ReturnsSuccess_WhenOrderIsPending()
        {
            var order = new PurchaseOrder
            {
                ID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Pending
            };

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.ApprovePurchaseOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(PurchaseOrderStatus.Approved, order.PurchaseOrderStatus);
        }

        [Fact]
        public async Task ApprovePurchaseOrder_ReturnsFailure_WhenCommitFails()
        {
            var order = new PurchaseOrder
            {
                ID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Pending
            };

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.ApprovePurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        // -------------------- CancelPurchaseOrder --------------------

        [Fact]
        public async Task CancelPurchaseOrder_ReturnsFailure_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            var result = await _service.CancelPurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        [Theory]
        [InlineData(PurchaseOrderStatus.PartiallyReceived)]
        [InlineData(PurchaseOrderStatus.Received)]
        [InlineData(PurchaseOrderStatus.Cancelled)]
        public async Task CancelPurchaseOrder_ReturnsFailure_WhenOrderCannotBeCancelled(
            PurchaseOrderStatus status)
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(new PurchaseOrder
                {
                    ID = 1,
                    PurchaseOrderStatus = status
                }));

            var result = await _service.CancelPurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelPurchaseOrder_ReturnsSuccess_WhenOrderIsCancelled()
        {
            var order = new PurchaseOrder
            {
                ID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Approved
            };

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.CancelPurchaseOrder(1);

            Assert.True(result.Succeeded);
            Assert.Equal(PurchaseOrderStatus.Cancelled, order.PurchaseOrderStatus);
        }

        [Fact]
        public async Task CancelPurchaseOrder_ReturnsFailure_WhenCommitFails()
        {
            var order = new PurchaseOrder
            {
                ID = 1,
                PurchaseOrderStatus = PurchaseOrderStatus.Approved
            };

            A.CallTo(() => _unitOfWork.PurchaseOrders.Get(1))
                .Returns(Task.FromResult(order));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.CancelPurchaseOrder(1);

            Assert.False(result.Succeeded);
        }

        // -------------------- GetPurchaseOrderDetails --------------------

        [Fact]
        public async Task GetPurchaseOrderDetails_ReturnsNull_WhenOrderDoesNotExist()
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.GetPurchaseOrderWithAllDependencies(1))
                .Returns(Task.FromResult<PurchaseOrder>(null!));

            var result = await _service.GetPurchaseOrderDetails(1);

            Assert.Null(result);
        }

        // -------------------- Helpers --------------------

        private void SetupSupplierAndRawMaterial()
        {
            A.CallTo(() => _unitOfWork.Suppliers.Get(1))
                .Returns(Task.FromResult(new Supplier { ID = 1 }));

            A.CallTo(() => _unitOfWork.RawMaterials.Get(2))
                .Returns(Task.FromResult(new RawMaterial
                {
                    ID = 2,
                    PurchasePrice = 20
                }));
        }

        private static CreatePurchaseOrderDTO CreateDTO()
        {
            return new CreatePurchaseOrderDTO
            {
                SupplierID = 1,
                RawMaterialID = 2,
                Quantity = 10,
                Tax = 5,
                Discount = 2,
                ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7))
            };
        }
    }
}
