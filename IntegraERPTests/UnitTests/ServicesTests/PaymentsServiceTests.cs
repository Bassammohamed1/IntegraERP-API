
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using FakeItEasy;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class PaymentsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService;
        private readonly ILogger<PaymentsService> _logger;
        private readonly PaymentsService _service;

        public PaymentsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _journalEntriesService = A.Fake<IJournalEntriesService>();
            _logger = A.Fake<ILogger<PaymentsService>>();

            _service = new PaymentsService(
                _unitOfWork,
                _journalEntriesService,
                _logger);

            SetupJournalSuccess();
        }

        private void SetupJournalSuccess()
        {
            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    A<int?>._,
                    A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = true
                }));
        }

        private static PaymentMethods GetNonCashOnDeliveryMethod()
        {
            return Enum.GetValues<PaymentMethods>()
                .First(x => x != PaymentMethods.CashOnDeleviery);
        }

        private CreatePaymentDTO CreatePurchasePayment(
            PaymentMethods? method = null)
        {
            return new CreatePaymentDTO
            {
                IsPurchaseTransfer = true,
                SupplierID = 10,
                Amount = 500,
                PaymentMethod = method ?? GetNonCashOnDeliveryMethod()
            };
        }

        private CreatePaymentDTO CreateSalesPayment(
            PaymentMethods? method = null)
        {
            return new CreatePaymentDTO
            {
                IsPurchaseTransfer = false,
                CustomerID = "Customer-1",
                SalesInvoiceID = 1,
                Amount = 500,
                PaymentMethod = method ?? GetNonCashOnDeliveryMethod()
            };
        }

        private void SetupPurchaseOrder(PurchaseOrder? order)
        {
            A.CallTo(() => _unitOfWork.PurchaseOrders.GetByPredicate(
                    A<Expression<Func<PurchaseOrder, bool>>>._))
                .Returns(Task.FromResult(order!));
        }

        private void SetupSalesOrder(SalesOrder? order)
        {
            A.CallTo(() => _unitOfWork.SalesOrders.GetByPredicate(
                    A<Expression<Func<SalesOrder, bool>>>._))
                .Returns(Task.FromResult(order!));
        }

        private void SetupSalesInvoice(SalesInvoice? invoice)
        {
            A.CallTo(() => _unitOfWork.SalesInvoices.GetByPredicate(
                    A<Expression<Func<SalesInvoice, bool>>>._))
                .Returns(Task.FromResult(invoice!));
        }

        private void SetupPaymentAdd()
        {
            A.CallTo(() => _unitOfWork.Payments.Add(A<Payment>._))
                .ReturnsLazily((Payment payment) =>
                    Task.FromResult(payment));
        }

        // ---------------- PURCHASE PAYMENTS ----------------

        [Fact]
        public async Task RecordPayment_PurchaseOrderDoesNotExist_ReturnsFailure()
        {
            SetupPurchaseOrder(null);

            var result = await _service.RecordPayment(
                CreatePurchasePayment());

            Assert.False(result.Succeeded);
            Assert.Contains("No purchase order", result.Error);
        }

        [Fact]
        public async Task RecordPayment_PurchaseCashOnDelivery_ReturnsSuccess()
        {
            SetupPurchaseOrder(new PurchaseOrder { SupplierID = 10 });
            SetupPaymentAdd();

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.RecordPayment(
                CreatePurchasePayment(PaymentMethods.CashOnDeleviery));

            Assert.True(result.Succeeded);

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    null,
                    A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task RecordPayment_PurchaseJournalEntryFails_ReturnsFailure()
        {
            SetupPurchaseOrder(new PurchaseOrder { SupplierID = 10 });

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    A<int?>._,
                    A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry failed."
                }));

            var result = await _service.RecordPayment(
                CreatePurchasePayment());

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry failed.", result.Error);

            A.CallTo(() => _unitOfWork.Payments.Add(A<Payment>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task RecordPayment_PurchasePaymentAddFails_ReturnsFailure()
        {
            SetupPurchaseOrder(new PurchaseOrder { SupplierID = 10 });

            A.CallTo(() => _unitOfWork.Payments.Add(A<Payment>._))
                .Returns(Task.FromResult<Payment>(null!));

            var result = await _service.RecordPayment(
                CreatePurchasePayment());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding payment.",
                result.Error);
        }

        [Fact]
        public async Task RecordPayment_PurchaseCommitFails_ReturnsFailure()
        {
            SetupPurchaseOrder(new PurchaseOrder { SupplierID = 10 });
            SetupPaymentAdd();

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.RecordPayment(
                CreatePurchasePayment());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding payment.",
                result.Error);
        }

        // ---------------- SALES PAYMENTS ----------------

        [Fact]
        public async Task RecordPayment_SalesOrderDoesNotExist_ReturnsFailure()
        {
            SetupSalesOrder(null);

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Contains("No sales order", result.Error);
        }

        [Theory]
        [InlineData(SalesOrderStatus.Pending)]
        [InlineData(SalesOrderStatus.Cancelled)]
        public async Task RecordPayment_SalesOrderInvalidStatus_ReturnsFailure(
            SalesOrderStatus status)
        {
            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = status
            });

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Contains(status.ToString(), result.Error);
        }

        [Fact]
        public async Task RecordPayment_SalesInvoiceDoesNotExist_ReturnsFailure()
        {
            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(null);

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Contains("No sales invoice", result.Error);
        }

        [Fact]
        public async Task RecordPayment_AmountExceedsRemainingInvoiceAmount_ReturnsFailure()
        {
            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 1000,
                PaidAmount = 700
            });

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Contains("Amount is over", result.Error);
        }

        [Fact]
        public async Task RecordPayment_SalesPayment_PartiallyPaysInvoice()
        {
            var invoice = new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 1000,
                PaidAmount = 200
            };

            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(invoice);
            SetupPaymentAdd();

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.True(result.Succeeded);
            Assert.Equal(700, invoice.PaidAmount);
            Assert.Equal(
                SalesInvoiceStatus.PartiallyPaid,
                invoice.SalesInvoiceStatus);
        }

        [Fact]
        public async Task RecordPayment_SalesPayment_FullyPaysInvoice()
        {
            var invoice = new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 500,
                PaidAmount = 0
            };

            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(invoice);
            SetupPaymentAdd();

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.True(result.Succeeded);
            Assert.Equal(500, invoice.PaidAmount);
            Assert.Equal(
                SalesInvoiceStatus.Paid,
                invoice.SalesInvoiceStatus);
        }

        [Fact]
        public async Task RecordPayment_SalesJournalEntryFails_ReturnsFailure()
        {
            var invoice = new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 1000,
                PaidAmount = 0
            };

            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(invoice);

            A.CallTo(() => _journalEntriesService.CreateJournalEntry(
                    A<int?>._,
                    A<IEnumerable<CreateJournalEntryLineDTO>>._))
                .Returns(Task.FromResult(new ProcessResult
                {
                    Succeeded = false,
                    Error = "Journal entry failed."
                }));

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry failed.", result.Error);

            A.CallTo(() => _unitOfWork.Payments.Add(A<Payment>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task RecordPayment_SalesPaymentAddFails_ReturnsFailure()
        {
            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 1000,
                PaidAmount = 0
            });

            A.CallTo(() => _unitOfWork.Payments.Add(A<Payment>._))
                .Returns(Task.FromResult<Payment>(null!));

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding payment.",
                result.Error);
        }

        [Fact]
        public async Task RecordPayment_SalesCommitFails_ReturnsFailure()
        {
            SetupSalesOrder(new SalesOrder
            {
                CustomerID = "Customer-1",
                SalesOrderStatus = SalesOrderStatus.Confirmed
            });

            SetupSalesInvoice(new SalesInvoice
            {
                ID = 1,
                CustomerID = "Customer-1",
                TotalAmount = 1000,
                PaidAmount = 0
            });

            SetupPaymentAdd();

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.RecordPayment(
                CreateSalesPayment());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while saving the operations in db.",
                result.Error);
        }
    }
}
