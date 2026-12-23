using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class PaymentsService(IUnitOfWork unitOfWork, IJournalEntriesService journalEntriesService, ILogger<PaymentsService> logger) : IPaymentsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<PaymentsService> _logger = logger;

        public async Task<ProcessResult> RecordPayment(CreatePaymentDTO data)
        {
            _logger.LogInformation("RecordPayment method running.");

            if (data.IsPurchaseTransfer)
            {
                var existingPuchaseOrder = await _unitOfWork.PurchaseOrders.GetByPredicate(po => po.SupplierID == data.SupplierID && (po.PurchaseOrderStatus != PurchaseOrderStatus.Pending || po.PurchaseOrderStatus != PurchaseOrderStatus.Cancelled));

                if (existingPuchaseOrder is null)
                {
                    _logger.LogError($"Process failed because no purchase order exist for supplier with id: {data.SupplierID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No purchase order exist for supplier with id: {data.SupplierID}." };
                }

                if (data.PaymentMethod == PaymentMethods.CashOnDeleviery)
                {
                    var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                    {
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 4,
                            Credit = data.Amount,
                            Debit = 0
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 8,
                            Credit = 0,
                            Debit = data.Amount
                        }
                    };

                    var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

                    if (!createJournalEntryResult.Succeeded)
                    {
                        _logger.LogError($"Process failed because{createJournalEntryResult.Error}.");

                        return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                    }
                }
                else
                {
                    var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                    {
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 1,
                            Credit = data.Amount,
                            Debit = 0
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 8,
                            Credit = 0,
                            Debit = data.Amount
                        }
                    };

                    var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

                    if (!createJournalEntryResult.Succeeded)
                    {
                        _logger.LogError($"Process failed because{createJournalEntryResult.Error}.");

                        return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                    }
                }

                var payment = new Payment
                {
                    SupplierID = data.SupplierID,
                    Amount = data.Amount,
                    PaymentMethod = data.PaymentMethod,
                    PaymentDate = DateTime.Now,
                    Notes = $"Creating a payment for a purchase transfer at {DateTime.Now} with amount: {data.Amount} to supplier with id: {data.SupplierID}.",
                    PaymentStatus = data.PaymentMethod == PaymentMethods.CashOnDeleviery ? PaymentStatus.Pending : PaymentStatus.Completed
                };

                var addedPayment = await _unitOfWork.Payments.Add(payment);

                var result = await _unitOfWork.Commit();

                if (addedPayment is not null && result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while adding payment.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding payment." };
                }
            }
            else
            {
                var existingSalesOrder = await _unitOfWork.SalesOrders.GetByPredicate(si => si.CustomerID == data.CustomerID);

                if (existingSalesOrder is null)
                {
                    _logger.LogError($"Process failed because no sales order exist for customer with id: {data.CustomerID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No sales order exist for customer with id: {data.CustomerID}." };
                }

                if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Pending || existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Cancelled)
                {
                    _logger.LogError($"Process failed because sales order for customer with id: {data.CustomerID} is {existingSalesOrder.SalesOrderStatus.ToString()}.");

                    return new ProcessResult { Succeeded = false, Error = $"Sales order for customer with id: {data.CustomerID} is {existingSalesOrder.SalesOrderStatus.ToString()}." };
                }

                var existingSalesInvoice = await _unitOfWork.SalesInvoices.GetByPredicate(si => si.CustomerID == data.CustomerID && si.ID == data.SalesInvoiceID);

                if (existingSalesInvoice is null)
                {
                    _logger.LogError($"Process failed because no sales invoice exist for customer with id: {data.CustomerID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No sales invoice exist for customer with id: {data.CustomerID}." };
                }

                if (!((existingSalesInvoice.TotalAmount - existingSalesInvoice.PaidAmount) >= data.Amount))
                {
                    _logger.LogError($"Process failed because amount is over than the required for sales invoice with id: {existingSalesInvoice.ID}.");

                    return new ProcessResult { Succeeded = false, Error = $"Amount is over than the required for sales invoice with id: {existingSalesInvoice.ID}." };
                }

                if (data.PaymentMethod == PaymentMethods.CashOnDeleviery)
                {
                    var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                    {
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 6,
                            Credit = data.Amount,
                            Debit = 0
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 5,
                            Credit = 0,
                            Debit = data.Amount
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 7,
                            Credit = 0,
                            Debit = data.Amount
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 3,
                            Credit = data.Amount,
                            Debit = 0
                        }
                    };

                    var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(existingSalesInvoice.ID, journalEntryLinesDTO);

                    if (!createJournalEntryResult.Succeeded)
                    {
                        _logger.LogError($"Process failed because{createJournalEntryResult.Error}.");

                        return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                    }
                }
                else
                {
                    var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                    {
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 6,
                            Credit = data.Amount,
                            Debit = 0
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 1,
                            Credit = 0,
                            Debit = data.Amount
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 7,
                            Credit = 0,
                            Debit = data.Amount
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 3,
                            Credit = data.Amount,
                            Debit = 0
                        }
                    };

                    var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(existingSalesInvoice.ID, journalEntryLinesDTO);

                    if (!createJournalEntryResult.Succeeded)
                    {
                        _logger.LogError($"Process failed because{createJournalEntryResult.Error}.");

                        return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                    }
                }

                var payment = new Payment
                {
                    SalesInvoiceID = data.SalesInvoiceID,
                    CustomerID = data.CustomerID,
                    Amount = data.Amount,
                    PaymentMethod = data.PaymentMethod,
                    PaymentDate = DateTime.Now,
                    Notes = $"Creating a payment for a selling transfer at {DateTime.Now} with amount: {data.Amount} from customer with id: {data.CustomerID}.",
                    PaymentStatus = data.PaymentMethod == PaymentMethods.CashOnDeleviery ? PaymentStatus.Pending : PaymentStatus.Completed
                };

                var addedPayment = await _unitOfWork.Payments.Add(payment);

                if (addedPayment is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding payment.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding payment." };
                }

                existingSalesInvoice.PaidAmount += data.Amount;

                if (existingSalesInvoice.PaidAmount == existingSalesInvoice.TotalAmount)
                    existingSalesInvoice.SalesInvoiceStatus = SalesInvoiceStatus.Paid;
                else
                    existingSalesInvoice.SalesInvoiceStatus = SalesInvoiceStatus.PartiallyPaid;

                var result = await _unitOfWork.Commit();

                if (result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving the operations in db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
                }
            }
        }
    }
}