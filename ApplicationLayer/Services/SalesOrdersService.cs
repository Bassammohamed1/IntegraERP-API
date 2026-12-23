using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class SalesOrdersService(IUnitOfWork unitOfWork, IUsersService usersService, ILogger<SalesOrdersService> logger) : ISalesOrdersService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IUsersService _usersService = usersService;
        private readonly ILogger<SalesOrdersService> _logger = logger;

        public async Task<IEnumerable<SalesOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.SalesOrders.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> CreateSalesOrder(CreateSalesOrderDTO data)
        {
            _logger.LogInformation("CreateSalesOrder method running.");

            var product = await _unitOfWork.Products.Get(data.ProductID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exist with id: {data.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {data.ProductID}." };
            }

            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == data.ProductID);

            if (productStock is null)
            {
                _logger.LogError($"Process failed because no stock avaliale for product with id: {data.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No stock avaliale for product with id: {data.ProductID}." };
            }

            if (data.Quantity > productStock.AvailableQuantity)
            {
                _logger.LogError($"Process failed because no avaliale quantity for product with id: {data.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No avaliale quantity for product with id: {data.ProductID}." };
            }

            var existingSalesOrder = await _unitOfWork.SalesOrders.GetByPredicate(so => so.CustomerID == _usersService.CurrentUserID);

            if (existingSalesOrder is not null && !(existingSalesOrder.SalesOrderStatus == SalesOrderStatus.PartiallyDelivered || existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Delivered || existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Cancelled))
            {
                var salesOrderItem = new SalesOrderItem
                {
                    ProductID = data.ProductID,
                    UnitPrice = product.SellingPrice,
                    Quantity = data.Quantity,
                    Discount = data.Discount,
                    Tax = data.Tax,
                    SalesOrderID = existingSalesOrder.ID
                };

                var addedSalesOrderItem = await _unitOfWork.SalesOrderItems.Add(salesOrderItem);

                if (addedSalesOrderItem is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding sales order item.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding sales order item." };
                }

                var resultOne = await _unitOfWork.Commit();

                if (resultOne > 0)
                {
                    existingSalesOrder.Notes = $"{existingSalesOrder} \rAdding product with id: {data.ProductID} to sales order with id: {existingSalesOrder.ID}";
                    existingSalesOrder.TotalQuantity += addedSalesOrderItem.Quantity;
                    existingSalesOrder.TaxAmount += addedSalesOrderItem.Tax;
                    existingSalesOrder.SubTotal += (addedSalesOrderItem.Quantity * product.SellingPrice) - addedSalesOrderItem.Discount;

                    var resultTwo = await _unitOfWork.Commit();

                    if (resultTwo > 0)
                        return new ProcessResult
                        {
                            Succeeded = true,
                            Model = new
                            {
                                ID = existingSalesOrder.ID,
                                OrderNumber = existingSalesOrder.OrderNumber,
                                OrderDate = existingSalesOrder.OrderDate,
                                ExpectedDeliveryDate = existingSalesOrder.ExpectedDeliveryDate,
                                Notes = existingSalesOrder.Notes,
                                SubTotal = existingSalesOrder.SubTotal,
                                TotalTax = existingSalesOrder.TaxAmount,
                                TotalAmount = existingSalesOrder.TotalAmount,
                                TotalQuantity = existingSalesOrder.TotalQuantity,
                                DeliveredQuantity = existingSalesOrder.DeliveredQuantity,
                                PurchaseOrderStatus = existingSalesOrder.SalesOrderStatus.ToString(),
                                SalesOrderItems = new
                                {
                                    ProductID = data.ProductID,
                                    Quantity = data.Quantity,
                                    UnitPrice = product.SellingPrice,
                                    Discount = data.Discount,
                                    Tax = data.Tax,
                                    Total = addedSalesOrderItem.Total
                                }
                            }
                        };
                }

                _logger.LogError("Process failed because something went wrong while adding order item.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding order item." };
            }
            else
            {
                var salesOrder = new SalesOrder
                {
                    ExpectedDeliveryDate = data.ExpectedDeliveryDate,
                    Notes = $"Creating a sales order for user with id: {_usersService.CurrentUserID} at: {DateTime.Now}",
                    OrderDate = DateOnly.FromDateTime(DateTime.Now),
                    CustomerID = _usersService.CurrentUserID,
                    SalesOrderStatus = SalesOrderStatus.Pending,
                    SubTotal = (data.Quantity * product.SellingPrice) - data.Discount,
                    TaxAmount = data.Tax,
                    TotalQuantity = data.Quantity
                };

                var addedSalesOrder = await _unitOfWork.SalesOrders.Add(salesOrder);

                if (addedSalesOrder is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding sales order.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding sales order." };
                }

                var resultOne = await _unitOfWork.Commit();

                if (resultOne == 0)
                {
                    _logger.LogError("Process failed because something went wrong while saving operation in db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving operation in db." };
                }

                var salesOrderItem = new SalesOrderItem
                {
                    ProductID = data.ProductID,
                    UnitPrice = product.SellingPrice,
                    Quantity = data.Quantity,
                    Discount = data.Discount,
                    Tax = data.Tax,
                    SalesOrderID = addedSalesOrder.ID
                };

                var addedSalesOrderItem = await _unitOfWork.SalesOrderItems.Add(salesOrderItem);

                if (addedSalesOrderItem is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding sales order item.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding sales order item." };
                }

                var resultTwo = await _unitOfWork.Commit();

                if (resultTwo > 0)
                    return new ProcessResult
                    {
                        Succeeded = true,
                        Model = new
                        {
                            ID = addedSalesOrder.ID,
                            OrderNumber = addedSalesOrder.OrderNumber,
                            OrderDate = addedSalesOrder.OrderDate,
                            ExpectedDeliveryDate = addedSalesOrder.ExpectedDeliveryDate,
                            Notes = addedSalesOrder.Notes,
                            SubTotal = addedSalesOrder.SubTotal,
                            TotalTax = addedSalesOrder.TaxAmount,
                            TotalAmount = addedSalesOrder.TotalAmount,
                            TotalQuantity = addedSalesOrder.TotalQuantity,
                            DeliveredQuantity = addedSalesOrder.DeliveredQuantity,
                            PurchaseOrderStatus = addedSalesOrder.SalesOrderStatus.ToString(),
                            SalesOrderItems = new
                            {
                                ProductID = data.ProductID,
                                Quantity = data.Quantity,
                                UnitPrice = product.SellingPrice,
                                Discount = data.Discount,
                                Tax = data.Tax,
                                Total = addedSalesOrderItem.Total
                            }
                        }
                    };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving operations in db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving operations in db." };
                }
            }
        }

        public async Task<ProcessResult> ConfirmSalesOrder(int salesOrderID)
        {
            _logger.LogInformation("ConfirmSalesOrder method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID, nameof(Dependencies.SalesOrderItems));

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Pending)
            {
                foreach (var salesOrderItem in existingSalesOrder.SalesOrderItems)
                {
                    var product = await _unitOfWork.Products.Get(salesOrderItem.ProductID);

                    if (product is null)
                    {
                        _logger.LogError($"Process failed because no product exist with id: {salesOrderItem.ProductID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {salesOrderItem.ProductID}." };
                    }

                    var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == salesOrderItem.ProductID);

                    if (productStock is null)
                    {
                        _logger.LogError($"Process failed because no stock avaliale for product with id: {salesOrderItem.ProductID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No stock avaliale for product with id: {salesOrderItem.ProductID}." };
                    }

                    if (salesOrderItem.Quantity > productStock.AvailableQuantity)
                    {
                        _logger.LogError($"Process failed because no avaliale quantity for product with id: {salesOrderItem.ProductID}.");

                        return new ProcessResult { Succeeded = false, Error = $"No avaliale quantity for product with id: {salesOrderItem.ProductID}." };
                    }

                    productStock.ReservedQuantity += salesOrderItem.Quantity;

                    if (productStock.AvailableQuantity == 0)
                        product.IsActive = false;
                }

                existingSalesOrder.SalesOrderStatus = SalesOrderStatus.Confirmed;

                var result = await _unitOfWork.Commit();

                if (result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving the operation db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation db." };
                }
            }

            _logger.LogError($"Process failed because no sales order with id: {salesOrderID} is pending order is {existingSalesOrder.SalesOrderStatus.ToString()}.");

            return new ProcessResult { Succeeded = false, Error = $"No sales order with id: {salesOrderID} is pending order is {existingSalesOrder.SalesOrderStatus.ToString()}." };
        }

        public async Task<ProcessResult> CancelSalesOrder(int salesOrderID)
        {
            _logger.LogInformation("CancelSalesOrder method running.");

            var existingSalesOrder = await _unitOfWork.SalesOrders.Get(salesOrderID, nameof(Dependencies.SalesOrderItems));

            if (existingSalesOrder is null)
            {
                _logger.LogError($"Process failed because no sales order exist with id: {salesOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No sales order exist with id: {salesOrderID}." };
            }

            if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Pending || existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Confirmed)
            {
                foreach (var salesOrderItem in existingSalesOrder.SalesOrderItems)
                {
                    if (existingSalesOrder.SalesOrderStatus == SalesOrderStatus.Confirmed)
                    {
                        var product = await _unitOfWork.Products.Get(salesOrderItem.ProductID);

                        if (product is null)
                        {
                            _logger.LogError($"Process failed because no product exist with id: {salesOrderItem.ProductID}.");

                            return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {salesOrderItem.ProductID}." };
                        }

                        var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == salesOrderItem.ProductID);

                        if (productStock is null)
                        {
                            _logger.LogError($"Process failed because no stock avaliale for product with id: {salesOrderItem.ProductID}.");

                            return new ProcessResult { Succeeded = false, Error = $"No stock avaliale for product with id: {salesOrderItem.ProductID}." };
                        }

                        productStock.ReservedQuantity -= salesOrderItem.Quantity;

                        if (!product.IsActive)
                            product.IsActive = true;
                    }
                }

                existingSalesOrder.SalesOrderStatus = SalesOrderStatus.Cancelled;

                var existingDelivery = await _unitOfWork.Deliveries.GetByPredicate(d => d.SalesOrderId == salesOrderID);

                if (existingDelivery is not null)
                    existingDelivery.DeliveryStatus = DeliveryStatus.Cancelled;

                var result = await _unitOfWork.Commit();

                if (result > 0)
                    return new ProcessResult { Succeeded = true };
                else
                {
                    _logger.LogError("Process failed because something went wrong while saving the operation db.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation db." };
                }
            }

            _logger.LogError($"Process failed because sales order with id: {salesOrderID} is already {existingSalesOrder.SalesOrderStatus.ToString()}.");

            return new ProcessResult { Succeeded = false, Error = $"Sales order with id: {salesOrderID} is already {existingSalesOrder.SalesOrderStatus.ToString()}." };
        }

        public async Task<SalesOrderDetailsDTO> GetSalesOrderDetails(int salesOrderID)
        {
            var salesOrder = await _unitOfWork.SalesOrders.GetSalesOrderWithAllDependencies(salesOrderID);

            return salesOrder is not null ? new SalesOrderDetailsDTO
            {
                ID = salesOrderID,
                OrderNumber = salesOrder.OrderNumber,
                OrderDate = salesOrder.OrderDate,
                ExpectedDeliveryDate = salesOrder.ExpectedDeliveryDate,
                SalesOrderStatus = salesOrder.SalesOrderStatus.ToString(),
                TotalQuantity = salesOrder.TotalQuantity,
                DeliveredQuantity = salesOrder.DeliveredQuantity,
                SubTotal = salesOrder.SubTotal,
                TaxAmount = salesOrder.TaxAmount,
                TotalAmount = salesOrder.TotalAmount,
                Notes = salesOrder.Notes,
                CustomerID = salesOrder.CustomerID,
                InvoiceID = salesOrder.SalesInvoice.ID,
                InvoiceDate = salesOrder.SalesInvoice.InvoiceDate,
                DueDate = salesOrder.SalesInvoice.DueDate,
                SalesInvoiceStatus = salesOrder.SalesInvoice.SalesInvoiceStatus.ToString(),
                PaidAmount = salesOrder.SalesInvoice.PaidAmount,
                DeliveryID = salesOrder.Delivery.ID,
                DeliveryNumber = salesOrder.Delivery.DeliveryNumber,
                DeliveryDate = salesOrder.Delivery.DeliveryDate,
                DeliveryStatus = salesOrder.Delivery.DeliveryStatus.ToString(),
                TotalShippedQuantity = salesOrder.Delivery.TotalShippedQuantity,
                SalesOrderItemsDetails = salesOrder.SalesOrderItems.Select(soi => new SalesOrderItemDetailsDTO
                {
                    ID = soi.ID,
                    Quantity = soi.Quantity,
                    Delivered = soi.Delivered,
                    UnitPrice = soi.UnitPrice,
                    Discount = soi.Discount,
                    Tax = soi.Tax,
                    Total = soi.Total,
                    ProductID = soi.ProductID,
                    ProductName = soi.Product.Name,
                    ProductDescription = soi.Product.Description,
                    UnitOfMeasure = soi.Product.UnitOfMeasure.ToString(),
                    IsActive = soi.Product.IsActive,
                    SellingPrice = soi.Product.SellingPrice,
                    CostPrice = soi.Product.CostPrice,
                    CategoryID = soi.Product.CategoryID,
                })
            } : null;
        }
    }
}