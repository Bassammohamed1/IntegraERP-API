using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class DeliveriesService(IUnitOfWork unitOfWork, IUsersService usersService, IJournalEntriesService journalEntriesService, ILogger<DeliveriesService> logger) : IDeliveriesService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IUsersService _usersService = usersService;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<DeliveriesService> _logger = logger;

        public async Task<ProcessResult> CreateDelivery(int salesOrderID)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID);

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            var existingDelivery = await _unitOfWork.Deliveries.GetByPredicate(d => d.SalesOrderId == salesOrderID);

            if (existingDelivery is null)
            {
                if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Confirmed)
                {
                    var delviery = new Delivery
                    {
                        Notes = $"Delivey taken at: {DateTime.Now} to sales order with id: {salesOrderID}.",
                        SalesOrderId = salesOrderID,
                        DeliveryStatus = DeliveryStatus.Pending,
                        DeliveryDate = DateOnly.FromDateTime(DateTime.Now),
                        DeliveredBy = _usersService.GetDeliverer().Result
                    };

                    var addedDelivery = await _unitOfWork.Deliveries.Add(delviery);

                    var result = await _unitOfWork.Commit();

                    if (addedDelivery is not null && result > 0)
                        return new ProcessResult { Succeeded = true };
                    else
                    {
                        _logger.LogError("Process failed because something went wrong while adding delivery in db.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding delivery in db." };
                    }
                }

                _logger.LogError($"Process failed because sales order with id: {salesOrderID} is {existingSalesOrder.SalesOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"Sales order with id: {salesOrderID} is {existingSalesOrder.SalesOrderStatus.ToString()}." };
            }

            _logger.LogError($"Process failed because delivery already was created for sales order with id: {salesOrderID}.");

            return new ProcessResult { Succeeded = false, Error = $"Delivery already was created for sales order with id: {salesOrderID}." };
        }

        public async Task<ProcessResult> ShipDelivery(ShippingDeliveryDTO data)
        {
            _logger.LogInformation("ShipDelivery method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(data.SalesOrderID, nameof(Dependencies.SalesOrderItems));

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {data.SalesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {data.SalesOrderID}." };
            }

            var existingSalesInvoice = await _unitOfWork.SalesInvoices.GetByPredicate(p => p.SalesOrderID == existingSalesOrder.ID);

            if (existingSalesInvoice is null)
            {
                _logger.LogError($"Process failed because can't ship delivery while no sales invoice exist for sales order with id: {data.SalesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"Can't ship delivery while no sales invoice exist for sales order with id: {data.SalesOrderID}." };
            }

            var existingPayment = await _unitOfWork.Payments.GetByPredicate(p => p.SalesInvoiceID == existingSalesInvoice.ID);

            if (existingPayment is null)
            {
                _logger.LogError($"Process failed because can't ship delivery while no payment exist for sales order with id: {data.SalesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"Can't ship delivery while no payment exist for sales order with id: {data.SalesOrderID}." };
            }

            if (data.ShippingOrderItems.Select(soi => soi.ProductID).ToHashSet().SetEquals(existingSalesOrder.SalesOrderItems.Select(soi => soi.ProductID)))
            {
                foreach (var salesOrderItem in data.ShippingOrderItems)
                {
                    var product = await _unitOfWork.Products.Get(salesOrderItem.ProductID);

                    if (product is null)
                    {
                        _logger.LogError($"Process failed because no product exist with id: {salesOrderItem.ProductID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {salesOrderItem.ProductID}." };
                    }

                    var productStock = await _unitOfWork.Stocks.GetByPredicate(s => s.ProductID == salesOrderItem.ProductID);

                    if (productStock is null)
                    {
                        _logger.LogError($"Process failed because no avaliable stock for a product with id: {salesOrderItem.ProductID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No avaliable stock for a product with id: {salesOrderItem.ProductID}." };
                    }

                    if (salesOrderItem.Quantity <= productStock.ReservedQuantity)
                    {
                        productStock.Quantity -= salesOrderItem.Quantity;
                        productStock.ReservedQuantity -= salesOrderItem.Quantity;

                        var existingSalesOrderItem = existingSalesOrder.SalesOrderItems.FirstOrDefault(soi => soi.ProductID == salesOrderItem.ProductID);

                        existingSalesOrderItem.Delivered += salesOrderItem.Quantity;
                    }
                    else
                    {
                        _logger.LogError($"Process failed because shipping quantity must be less than or equal reserved quantity for product with id: {salesOrderItem.ProductID} in sales order with id: {data.SalesOrderID}.");

                        return new ProcessResult { Succeeded = false, Error = $"Shipping quantity must be less than or equal reserved quantity for product with id: {salesOrderItem.ProductID} in sales order with id: {data.SalesOrderID}." };
                    }

                    if (salesOrderItem.Quantity > 0)
                    {
                        var stockMovement = new StockMovement
                        {
                            MovementDate = DateTime.Now,
                            MovementType = MovementType.StockOut,
                            ReferenceNumber = $"SOUT P-{salesOrderItem.ProductID}",
                            Notes = $"Stock out for a product with id: {salesOrderItem.ProductID} with quantity: {salesOrderItem.Quantity} for a sales order id: {data.SalesOrderID}.",
                            WarehouseID = _unitOfWork.Warehouses.GetByPredicate(w => w.Name == WarehousesNames.FinishedGoodsWarehouse).Result.ID,
                            Quantity = salesOrderItem.Quantity,
                            ProductID = salesOrderItem.ProductID
                        };

                        var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

                        if (addedStockMovement is null)
                        {
                            _logger.LogError("Process failed because something went wrong while adding stock movement.");

                            return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
                        }
                    }
                }

                var existingDelivery = await _unitOfWork.Deliveries.GetByPredicate(d => d.SalesOrderId == data.SalesOrderID);

                if (existingDelivery is null)
                {
                    _logger.LogError($"Process failed because no exist delivery for a sales order with id: {data.SalesOrderID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No exist delivery for a sales order with id: {data.SalesOrderID}." };
                }

                existingSalesOrder.SalesOrderStatus = SalesOrderStatus.Shipped;

                existingDelivery.TotalShippedQuantity += data.ShippingOrderItems.Sum(soi => soi.Quantity);
                existingDelivery.Notes = $"{existingDelivery.Notes} \rshipped {data.ShippingOrderItems.Sum(soi => soi.Quantity)} at {DateTime.Now}.";
                existingDelivery.DeliveryStatus = DeliveryStatus.Shipped;

                var result = await _unitOfWork.Commit();

                if (result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving the operations in db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
                }
            }

            _logger.LogError("Process failed because product ids don't match with the existing sales order id.");

            return new ProcessResult { Succeeded = false, Error = "Product ids don't match with the existing sales order id." };
        }

        public async Task<ProcessResult> CompleteSalesOrderDelivery(int salesOrderID)
        {
            _logger.LogInformation("CompleteSalesOrderDelivery method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID);

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            var existingDelivery = await _unitOfWork.Deliveries.GetByPredicate(d => d.SalesOrderId == salesOrderID);

            if (existingDelivery is null)
            {
                _logger.LogError($"Process failed because no delivery exist for sales order with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No delivery exist for sales order with id: {salesOrderID}." };
            }

            if (existingDelivery.DeliveryStatus != DeliveryStatus.Shipped)
            {
                _logger.LogError($"Process failed because delivery status for sales order with id: {salesOrderID} is {existingDelivery.DeliveryStatus.ToString()}");

                return new ProcessResult { Succeeded = false, Error = $"Delivery status for sales order with id: {salesOrderID} is {existingDelivery.DeliveryStatus.ToString()}" };
            }

            var existingPayment = await _unitOfWork.Payments.GetByPredicate(p => p.CustomerID == existingSalesOrder.CustomerID);

            if (existingPayment is null)
            {
                _logger.LogError($"Process failed because no payment exist for customer id: {existingSalesOrder.CustomerID} to sales order with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No payment exist for customer id: {existingSalesOrder.CustomerID} to sales order with id: {salesOrderID}." };
            }

            if (existingPayment.PaymentMethod == PaymentMethods.CashOnDeleviery)
            {
                existingPayment.PaymentStatus = PaymentStatus.Completed;

                var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                    {
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 5,
                            Credit = existingPayment.Amount,
                            Debit = 0
                        },
                        new CreateJournalEntryLineDTO
                        {
                            AccountID = 1,
                            Credit = 0,
                            Debit = existingPayment.Amount
                        }
                    };

                var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

                if (!createJournalEntryResult.Succeeded)
                {
                    _logger.LogError($"Process failed because {createJournalEntryResult.Error}.");

                    return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                }
            }

            existingSalesOrder.DeliveredQuantity += existingDelivery.TotalShippedQuantity;

            if (existingSalesOrder.DeliveredQuantity == existingSalesOrder.TotalQuantity)
                existingSalesOrder.SalesOrderStatus = SalesOrderStatus.Delivered;
            else
                existingSalesOrder.SalesOrderStatus = SalesOrderStatus.PartiallyDelivered;

            existingDelivery.DeliveryStatus = DeliveryStatus.Deliverred;
            existingDelivery.Notes = $"{existingDelivery.Notes} \rDelivered at: {DateTime.Now}";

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