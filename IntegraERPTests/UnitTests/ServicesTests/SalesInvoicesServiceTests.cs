using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;
using FakeItEasy;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class SalesInvoicesServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsersService _usersService;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly SalesInvoicesService _service;

        public SalesInvoicesServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _usersService = A.Fake<IUsersService>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();

            _service = new SalesInvoicesService(
                _unitOfWork,
                _usersService,
                _journalEntriesService,
                A.Fake<ILogger<SalesInvoicesService>>());
        }

        [Fact]
        public async Task GetAll_ReturnsSalesInvoices()
        {
            var invoices = new List<SalesInvoice>
            {
                new() { ID = 1 },
                new() { ID = 2 }
            };

            A.CallTo(() => _unitOfWork.SalesInvoices.GetAll(
                0, 0, null, null, null))
                .Returns(invoices);

            var result = await _service.GetAll(0, 0, null, null, null);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task CreateSalesInvoice_SalesOrderDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns((SalesOrder)null!);

            var result = await _service.CreateSalesInvoice(1);

            Assert.False(result.Succeeded);
            Assert.Contains("No sales order", result.Error);
        }

        [Fact]
        public async Task CreateSalesInvoice_SalesOrderNotConfirmed_ReturnsFailure()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Pending
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1)).Returns(order);

            var result = await _service.CreateSalesInvoice(1);

            Assert.False(result.Succeeded);
            A.CallTo(() => _unitOfWork.SalesInvoices.Add(A<SalesInvoice>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task CreateSalesInvoice_InvoiceAlreadyExists_ReturnsFailure()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Confirmed
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1)).Returns(order);
            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(new SalesInvoice { ID = 10 });

            var result = await _service.CreateSalesInvoice(1);

            Assert.False(result.Succeeded);
            Assert.Contains("already exist", result.Error);
        }

        [Fact]
        public async Task CreateSalesInvoice_ValidOrder_CreatesInvoice()
        {
            var order = new SalesOrder
            {
                ID = 1,
                CustomerID = "customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed,
                ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                SubTotal = 100,
                TaxAmount = 14
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1)).Returns(order);
            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns((SalesInvoice)null!);

            A.CallTo(() => _unitOfWork.SalesInvoices.Add(A<SalesInvoice>._))
                .ReturnsLazily((SalesInvoice invoice) =>
                {
                    invoice.ID = 5;
                    return invoice;
                });

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.CreateSalesInvoice(1);

            Assert.True(result.Succeeded);
            A.CallTo(() => _unitOfWork.SalesInvoices.Add(
                A<SalesInvoice>.That.Matches(i =>
                    i.SalesOrderID == 1 &&
                    i.CustomerID == "customer-1" &&
                    i.SalesInvoiceStatus == SalesInvoiceStatus.Pending)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task CreateSalesInvoice_CommitFails_ReturnsFailure()
        {
            var order = new SalesOrder
            {
                ID = 1,
                SalesOrderStatus = SalesOrderStatus.Confirmed
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1)).Returns(order);
            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns((SalesInvoice)null!);
            A.CallTo(() => _unitOfWork.SalesInvoices.Add(A<SalesInvoice>._))
                .Returns(new SalesInvoice { ID = 5 });
            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(0));

            var result = await _service.CreateSalesInvoice(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelInvoice_SalesOrderDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns((SalesOrder)null!);

            var result = await _service.CancelInvoice(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelInvoice_SalesOrderNotCancelled_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Confirmed
                });

            var result = await _service.CancelInvoice(1);

            Assert.False(result.Succeeded);
            Assert.Contains("cancel Sales order first", result.Error);
        }

        [Fact]
        public async Task CancelInvoice_InvoiceDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Cancelled
                });

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns((SalesInvoice)null!);

            var result = await _service.CancelInvoice(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CancelInvoice_PendingInvoice_CancelsInvoice()
        {
            var invoice = new SalesInvoice
            {
                ID = 5,
                SalesOrderID = 1,
                SalesInvoiceStatus = SalesInvoiceStatus.Pending
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Cancelled
                });

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(invoice);

            A.CallTo(() => _unitOfWork.Commit()).Returns(Task.FromResult(1));

            var result = await _service.CancelInvoice(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesInvoiceStatus.Cancelled, invoice.SalesInvoiceStatus);
        }

        [Fact]
        public async Task CancelInvoice_PaidInvoiceWithoutCompletedPayment_ReturnsFailure()
        {
            var invoice = new SalesInvoice
            {
                ID = 5,
                CustomerID = "customer-1",
                SalesInvoiceStatus = SalesInvoiceStatus.Paid
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Cancelled
                });

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(invoice);

            A.CallTo(() => _unitOfWork.Payments.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<Payment, bool>>>._))
                .Returns((Payment)null!);

            var result = await _service.CancelInvoice(1);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task CheckInvoiceDueDate_InvoiceIsOverdue_UpdatesStatus()
        {
            var invoice = new SalesInvoice
            {
                ID = 5,
                SalesOrderID = 1,
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
                SalesInvoiceStatus = SalesInvoiceStatus.Pending
            };

            A.CallTo(() => _unitOfWork.SalesOrders.Get(1))
                .Returns(new SalesOrder
                {
                    ID = 1,
                    SalesOrderStatus = SalesOrderStatus.Confirmed
                });

            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(invoice);

            A.CallTo(() => _unitOfWork.Commit())
              .Returns(1);

            var result = await _service.CheckInvoiceDueDate(1);

            Assert.True(result.Succeeded);
            Assert.Equal(SalesInvoiceStatus.Overdue, invoice.SalesInvoiceStatus);
        }

        [Fact]
        public async Task CheckInvoicesDueDate_NoInvoices_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesInvoices.GetAll())
                .Returns(new List<SalesInvoice>());

            var result = await _service.CheckInvoicesDueDate();

            Assert.False(result.Succeeded);
            Assert.Contains("No sales invoices", result.Error);
        }

        [Fact]
        public async Task GetInvoiceBalance_InvoiceExists_ReturnsPaidAndUnpaidAmounts()
        {
            A.CallTo(() => _unitOfWork.SalesInvoices.Get(5))
                .Returns(new SalesInvoice
                {
                    ID = 5,
                    TotalAmount = 100,
                    PaidAmount = 40
                });

            var result = await _service.GetInvoiceBalance(5);

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
        }

        [Fact]
        public async Task GetInvoiceBalance_InvoiceDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesInvoices.Get(5))
                .Returns((SalesInvoice)null!);

            var result = await _service.GetInvoiceBalance(5);

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task GetCustomerOutstandingBalance_UserExists_ReturnsTotalOutstanding()
        {
            A.CallTo(() => _usersService.IsUserExist("customer-1"))
                .Returns(true);

            A.CallTo(() => _unitOfWork.SalesInvoices.GetAllByPredicate(
                A<System.Linq.Expressions.Expression<Func<SalesInvoice, bool>>>._))
                .Returns(new List<SalesInvoice>
                {
                    new() { TotalAmount = 100, PaidAmount = 40 },
                    new() { TotalAmount = 200, PaidAmount = 50 }
                });

            var result = await _service.GetCustomerOutstandingBalance("customer-1");

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
        }

        [Fact]
        public async Task GetCustomerOutstandingBalance_UserDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _usersService.IsUserExist("customer-1"))
                .Returns(false);

            var result = await _service.GetCustomerOutstandingBalance("customer-1");

            Assert.False(result.Succeeded);
        }
    }
}