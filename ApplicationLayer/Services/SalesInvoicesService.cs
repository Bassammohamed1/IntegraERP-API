using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class SalesInvoicesService(IUnitOfWork unitOfWork, IUsersService usersService, IJournalEntriesService journalEntriesService, ILogger<SalesInvoicesService> logger) : ISalesInvoicesService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IUsersService _usersService = usersService;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<SalesInvoicesService> _logger = logger;

        public async Task<IEnumerable<SalesInvoice>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.SalesInvoices.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> CreateSalesInvoice(int salesOrderID)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID);

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            if (existingSalesOrder.SalesOrderStatus != SalesOrderStatus.Confirmed)
            {
                _logger.LogError($"Process failed because sales order with id: {salesOrderID} is {existingSalesOrder.SalesOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"Sales order with id: {salesOrderID} is {existingSalesOrder.SalesOrderStatus.ToString()}." };
            }

            var existingSalesInvoice = await _unitOfWork.SalesInvoices.GetByPredicate(si => si.SalesOrderID == salesOrderID);

            if (existingSalesInvoice is null)
            {
                var salesInvoice = new SalesInvoice
                {
                    InvoiceDate = DateOnly.FromDateTime(DateTime.Now),
                    DueDate = existingSalesOrder.ExpectedDeliveryDate,
                    CustomerID = existingSalesOrder.CustomerID,
                    SalesInvoiceStatus = SalesInvoiceStatus.Pending,
                    SalesOrderID = salesOrderID,
                    SubTotal = existingSalesOrder.SubTotal,
                    TaxAmount = existingSalesOrder.TaxAmount,
                    TotalAmount = existingSalesOrder.TotalAmount
                };

                var addedSalesInvoice = await _unitOfWork.SalesInvoices.Add(salesInvoice);

                var result = await _unitOfWork.Commit();

                if (addedSalesInvoice is not null && result > 0)
                    return new ProcessResult
                    {
                        Succeeded = true,
                        Model = new
                        {
                            ID = addedSalesInvoice.ID,
                            InvoiceDate = addedSalesInvoice.InvoiceDate,
                            DueDate = addedSalesInvoice.DueDate,
                            CustomerID = addedSalesInvoice.CustomerID,
                            SalesInvoiceStatus = addedSalesInvoice.SalesInvoiceStatus.ToString(),
                            SalesOrderID = addedSalesInvoice.SalesOrderID,
                            SubTotal = addedSalesInvoice.SubTotal,
                            TaxAmount = addedSalesInvoice.TaxAmount,
                            TotalAmount = addedSalesInvoice.TotalAmount
                        }
                    };
                else
                {
                    _logger.LogError("Process failed because something went wrong while adding sales invoice.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding sales invoice." };
                }
            }

            _logger.LogError($"Process failed because sales invoice already exist for sales order with id: {salesOrderID}.");

            return new ProcessResult { Succeeded = false, Error = $"Sales invoice already exist for sales order with id: {salesOrderID}." };
        }

        public async Task<ProcessResult> CancelInvoice(int salesOrderID)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID);

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            if (existingSalesOrder.SalesOrderStatus != SalesOrderStatus.Cancelled)
            {
                _logger.LogError($"Process failed because you must cancel Sales order first sales order is {existingSalesOrder.SalesOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"You must cancel Sales order first sales order is {existingSalesOrder.SalesOrderStatus.ToString()}." };
            }

            var existingSalesInvoice = await _unitOfWork.SalesInvoices.GetByPredicate(so => so.SalesOrderID == salesOrderID);

            if (existingSalesInvoice is null)
            {
                _logger.LogError($"Process failed because no sales invoice exist related to sales order ID: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales invoice exist related to sales order ID: {salesOrderID}." };
            }

            if (existingSalesInvoice.SalesInvoiceStatus != SalesInvoiceStatus.Cancelled)
            {
                if (existingSalesInvoice.SalesInvoiceStatus == SalesInvoiceStatus.PartiallyPaid || existingSalesInvoice.SalesInvoiceStatus == SalesInvoiceStatus.Paid)
                {
                    var existingPayment = await _unitOfWork.Payments.GetByPredicate(p => p.CustomerID == existingSalesInvoice.CustomerID && p.SalesInvoiceID == existingSalesInvoice.ID);

                    if (existingPayment is null || existingPayment.PaymentStatus != PaymentStatus.Completed)
                    {
                        _logger.LogError($"Process failed because no completed payment exist for sales invoice with id: {existingSalesInvoice.ID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No completed payment exist for sales invoice with id: {existingSalesInvoice.ID}." };
                    }

                    var existingJournalEntry = await _unitOfWork.JournalEntries.GetByPredicate(je => je.SalesInvoiceID == existingSalesInvoice.ID);

                    if (existingJournalEntry is null || existingJournalEntry.JournalEntryStatus != JournalEntryStatus.Posted)
                    {
                        _logger.LogError($"Process failed because no journal entry posted exist for sales invoice with id: {existingSalesInvoice.ID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No journal entry posted exist for sales invoice with id: {existingSalesInvoice.ID}." };
                    }

                    var reverseResult = await _journalEntriesService.ReverseJournalEntry(existingJournalEntry.ID);

                    if (!reverseResult.Succeeded)
                    {
                        _logger.LogError($"Process failed because{reverseResult.Error}.");

                        return new ProcessResult { Succeeded = false, Error = reverseResult.Error };
                    }

                    existingPayment.PaymentStatus = PaymentStatus.Cancelled;
                }

                existingSalesInvoice.SalesInvoiceStatus = SalesInvoiceStatus.Cancelled;

                var result = await _unitOfWork.Commit();

                if (result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving the operations in db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
                }
            }

            _logger.LogError($"Process failed because sales invoice is already {existingSalesInvoice.SalesInvoiceStatus.ToString()}.");

            return new ProcessResult { Succeeded = false, Error = $"Sales invoice is already {existingSalesInvoice.SalesInvoiceStatus.ToString()}." };
        }

        public async Task<ProcessResult> CheckInvoiceDueDate(int salesOrderID)
        {
            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID);

            if (existingSalesOrder is null)
                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };

            var existingSalesInvoice = await _unitOfWork.SalesInvoices.GetByPredicate(so => so.SalesOrderID == salesOrderID);

            if (existingSalesInvoice is null)
                return new ProcessResult { Succeeded = false, Error = $"No sales invoice exist related to sales order ID: {salesOrderID}." };

            if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Cancelled)
                return new ProcessResult { Succeeded = false, Error = $"Sales order with id: {existingSalesOrder.ID} related to sales invoice with id: {existingSalesInvoice.ID} is {existingSalesOrder.SalesOrderStatus.ToString()}." };

            if (DateOnly.FromDateTime(DateTime.Now) >= existingSalesInvoice.DueDate)
            {
                existingSalesInvoice.SalesInvoiceStatus = SalesInvoiceStatus.Overdue;

                var result = await _unitOfWork.Commit();

                return result > 0 ? new ProcessResult { Succeeded = true, Model = $"Sales invoice with id: {existingSalesInvoice.ID} is dueed." }
                : new ProcessResult { Succeeded = false, Model = "Something went wrong while saving the operation in db." };
            }

            return new ProcessResult { Succeeded = true, Model = $"Sales invoice with id: {existingSalesInvoice} is not dueed yet." };
        }

        public async Task<ProcessResult> CheckInvoicesDueDate()
        {
            var existingSalesInvoices = await _unitOfWork.SalesInvoices.GetAll();

            if (!existingSalesInvoices.Any())
                return new ProcessResult { Succeeded = false, Error = "No sales invoices exist." };

            foreach (var salesInvoice in existingSalesInvoices)
            {
                var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesInvoice.SalesOrderID);

                if (existingSalesOrder is null)
                    return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesInvoice.SalesOrderID}." };

                if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Cancelled)
                    return new ProcessResult { Succeeded = false, Error = $"Sales order with id: {salesInvoice.SalesOrderID} related to sales invoice with id: {salesInvoice.ID} is {existingSalesOrder.SalesOrderStatus.ToString()}." };

                if (DateOnly.FromDateTime(DateTime.Now) >= salesInvoice.DueDate)
                    salesInvoice.SalesInvoiceStatus = SalesInvoiceStatus.Overdue;
            }

            var result = await _unitOfWork.Commit();

            return result > 0 ? new ProcessResult { Succeeded = true }
            : new ProcessResult { Succeeded = false, Model = "Something went wrong while saving the operation in db." };
        }

        public async Task<ProcessResult> GetInvoiceBalance(int salesInvoiceID)
        {
            var existingSalesInvoice = await _unitOfWork.SalesInvoices.Get(salesInvoiceID);

            if (existingSalesInvoice is null)
                return new ProcessResult { Succeeded = false, Error = $"No sales invoice exist with id: {salesInvoiceID}." };

            return new ProcessResult
            {
                Succeeded = true,
                Model = new
                {
                    PaidAmount = existingSalesInvoice.PaidAmount,
                    UnPaidAmount = existingSalesInvoice.TotalAmount - existingSalesInvoice.PaidAmount,
                }
            };
        }

        public async Task<ProcessResult> GetCustomerOutstandingBalance(string customerID)
        {
            if (await _usersService.IsUserExist(customerID))
            {
                var totalUnPaidAmount = (await _unitOfWork.SalesInvoices.GetAllByPredicate(si => si.CustomerID == customerID))
               .Sum(si => (si.TotalAmount - si.PaidAmount));

                return new ProcessResult { Succeeded = true, Model = new { TotalUnPaidAmount = totalUnPaidAmount } };
            }

            return new ProcessResult { Succeeded = false, Error = $"No customer exist with id: {customerID}." };
        }
    }
}