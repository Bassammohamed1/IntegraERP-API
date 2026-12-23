using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class PurchaseOrdersService(IUnitOfWork unitOfWork, ILogger<PurchaseOrdersService> logger) : IPurchaseOrdersService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<PurchaseOrdersService> _logger = logger;

        public async Task<IEnumerable<PurchaseOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.PurchaseOrders.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> CreatePurchaseOrder(CreatePurchaseOrderDTO data)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var supplier = await _unitOfWork.Suppliers.Get(data.SupplierID);

            if (supplier is null)
            {
                _logger.LogError($"Process failed because no supplier exist with id: {data.SupplierID}.");

                return new ProcessResult { Succeeded = false, Error = $"No supplier exist with id: {data.SupplierID}." };
            }

            var rawMaterial = await _unitOfWork.RawMaterials.Get(data.RawMaterialID);

            if (rawMaterial is null)
            {
                _logger.LogError($"Process failed because no raw material exist with id: {data.RawMaterialID}.");

                return new ProcessResult { Succeeded = false, Error = $"No raw material exist with id: {data.RawMaterialID}." };
            }

            var existingPurchaseOrder = await _unitOfWork.PurchaseOrders.GetByPredicate(po => po.SupplierID == data.SupplierID && po.PurchaseOrderStatus == PurchaseOrderStatus.Pending);

            if (existingPurchaseOrder is not null && !(existingPurchaseOrder.PurchaseOrderStatus == PurchaseOrderStatus.PartiallyReceived || existingPurchaseOrder.PurchaseOrderStatus == PurchaseOrderStatus.Received || existingPurchaseOrder.PurchaseOrderStatus == PurchaseOrderStatus.Cancelled))
            {
                var purchaseOrderItem = new PurchaseOrderItem
                {
                    Quantity = data.Quantity,
                    Tax = data.Tax,
                    UnitPrice = rawMaterial.PurchasePrice,
                    Discount = data.Discount,
                    RawMaterialID = data.RawMaterialID,
                    PurchaseOrderID = existingPurchaseOrder.ID
                };

                var AddedPurchaseOrderItem = await _unitOfWork.PurchaseOrderItems.Add(purchaseOrderItem);

                if (AddedPurchaseOrderItem is not null)
                {
                    var result = await _unitOfWork.Commit();

                    if (result > 0)
                    {
                        existingPurchaseOrder.SubTotal += (AddedPurchaseOrderItem.Quantity * rawMaterial.PurchasePrice) - AddedPurchaseOrderItem.Discount;
                        existingPurchaseOrder.TaxAmount += AddedPurchaseOrderItem.Tax;
                        existingPurchaseOrder.TotalQuantity += AddedPurchaseOrderItem.Quantity;
                        existingPurchaseOrder.Notes = $"Adding raw material with id: {data.RawMaterialID} to sales order with id: {existingPurchaseOrder.ID}";

                        await _unitOfWork.Commit();

                        return new ProcessResult
                        {
                            Succeeded = true,
                            Model = new
                            {
                                ID = existingPurchaseOrder.ID,
                                OrderNumber = existingPurchaseOrder.OrderNumber,
                                OrderDate = existingPurchaseOrder.OrderDate,
                                ExpectedDeliveryDate = existingPurchaseOrder.ExpectedDeliveryDate,
                                Notes = existingPurchaseOrder.Notes,
                                SubTotal = existingPurchaseOrder.SubTotal,
                                TotalTax = existingPurchaseOrder.TaxAmount,
                                TotalAmount = existingPurchaseOrder.TotalAmount,
                                TotalQuantity = existingPurchaseOrder.TotalQuantity,
                                ReceivedQuantity = existingPurchaseOrder.ReceivedQuantity,
                                PurchaseOrderStatus = existingPurchaseOrder.PurchaseOrderStatus.ToString(),
                                SupplierID = existingPurchaseOrder.SupplierID,
                                PurchaseOrderItem = new
                                {
                                    RawMaterailID = data.RawMaterialID,
                                    Quantity = data.Quantity,
                                    UnitPrice = rawMaterial.PurchasePrice,
                                    Discount = data.Discount,
                                    Tax = data.Tax,
                                    Total = AddedPurchaseOrderItem.Total
                                }
                            }
                        };
                    }
                    else
                    {
                        _logger.LogError("Process failed because something went wrong while adding purchase order item.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding purchase order item." };
                    }
                }

                _logger.LogError("Process failed because something went wrong while adding purchase order item.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding purchase order item." };
            }
            else
            {
                var purchaseOrder = new PurchaseOrder
                {
                    ExpectedDeliveryDate = data.ExpectedDeliveryDate,
                    Notes = $"Creating a purchase order at: {DateTime.Now} from supplier with id: {data.SupplierID}.",
                    SupplierID = data.SupplierID,
                    TaxAmount = data.Tax,
                    SubTotal = (data.Quantity * rawMaterial.PurchasePrice) - data.Discount,
                    TotalQuantity = data.Quantity
                };

                var AddedPurchaseOrder = await _unitOfWork.PurchaseOrders.Add(purchaseOrder);

                var resultOne = await _unitOfWork.Commit();

                if (AddedPurchaseOrder is null || resultOne <= 0)
                {
                    _logger.LogError("Process failed because something went wrong while adding purchase order.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding purchase order." };
                }

                var purchaseOrderItem = new PurchaseOrderItem
                {
                    Quantity = data.Quantity,
                    Tax = data.Tax,
                    UnitPrice = rawMaterial.PurchasePrice,
                    Discount = data.Discount,
                    RawMaterialID = data.RawMaterialID,
                    PurchaseOrderID = AddedPurchaseOrder.ID
                };

                var AddedPurchaseOrderItem = await _unitOfWork.PurchaseOrderItems.Add(purchaseOrderItem);

                var result = await _unitOfWork.Commit();

                if (AddedPurchaseOrderItem is not null && result > 0)
                    return new ProcessResult
                    {
                        Succeeded = true,
                        Model = new
                        {
                            ID = AddedPurchaseOrder.ID,
                            OrderNumber = AddedPurchaseOrder.OrderNumber,
                            OrderDate = AddedPurchaseOrder.OrderDate,
                            ExpectedDeliveryDate = AddedPurchaseOrder.ExpectedDeliveryDate,
                            Notes = AddedPurchaseOrder.Notes,
                            SubTotal = AddedPurchaseOrder.SubTotal,
                            TotalTax = AddedPurchaseOrder.TaxAmount,
                            TotalAmount = AddedPurchaseOrder.TotalAmount,
                            TotalQuantity = AddedPurchaseOrder.TotalQuantity,
                            ReceivedQuantity = AddedPurchaseOrder.ReceivedQuantity,
                            PurchaseOrderStatus = AddedPurchaseOrder.PurchaseOrderStatus.ToString(),
                            SupplierID = AddedPurchaseOrder.SupplierID,
                            PurchaseOrderItem = new
                            {
                                RawMaterailID = data.RawMaterialID,
                                Quantity = data.Quantity,
                                UnitPrice = rawMaterial.PurchasePrice,
                                Discount = data.Discount,
                                Tax = data.Tax,
                                Total = AddedPurchaseOrderItem.Total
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

        public async Task<ProcessResult> ApprovePurchaseOrder(int purchaseOrderID)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var existingProductionOrder = await _unitOfWork.PurchaseOrders.Get(purchaseOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no purchase order exist with ID: {purchaseOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No purchase order exist with ID: {purchaseOrderID}." };
            }

            if (existingProductionOrder.PurchaseOrderStatus == PurchaseOrderStatus.Pending)
                existingProductionOrder.PurchaseOrderStatus = PurchaseOrderStatus.Approved;
            else
            {
                _logger.LogError($"Process failed because no purchase order with id: {purchaseOrderID} is pending order is {existingProductionOrder.PurchaseOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"No purchase order with id: {purchaseOrderID} is pending order is {existingProductionOrder.PurchaseOrderStatus.ToString()}." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because something went wrong while saving the operation in db.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation in db." };
            }
        }

        public async Task<ProcessResult> CancelPurchaseOrder(int purchaseOrderID)
        {
            _logger.LogInformation("CancelPurchaseOrder method running.");

            var existingProductionOrder = await _unitOfWork.PurchaseOrders.Get(purchaseOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no purchase order exist with ID: {purchaseOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No purchase order exist with ID: {purchaseOrderID}." };
            }

            if (existingProductionOrder.PurchaseOrderStatus != PurchaseOrderStatus.PartiallyReceived && existingProductionOrder.PurchaseOrderStatus != PurchaseOrderStatus.Received && existingProductionOrder.PurchaseOrderStatus != PurchaseOrderStatus.Cancelled)
                existingProductionOrder.PurchaseOrderStatus = PurchaseOrderStatus.Cancelled;
            else
            {
                _logger.LogError($"Process failed because purchase order with id: {purchaseOrderID} is already {existingProductionOrder.PurchaseOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"Purchase order with id: {purchaseOrderID} is already {existingProductionOrder.PurchaseOrderStatus.ToString()}." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because something went wrong while saving the operation in db.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation in db." };
            }
        }

        public async Task<PurchaseOrderDetailsDTO> GetPurchaseOrderDetails(int purchaseOrderID)
        {
            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetPurchaseOrderWithAllDependencies(purchaseOrderID);

            return purchaseOrder is not null ? new PurchaseOrderDetailsDTO
            {
                ID = purchaseOrder.ID,
                OrderNumber = purchaseOrder.OrderNumber,
                OrderDate = purchaseOrder.OrderDate,
                ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                SubTotal = purchaseOrder.SubTotal,
                Tax = purchaseOrder.TaxAmount,
                TotalAmount = purchaseOrder.TotalAmount,
                TotalQuantity = purchaseOrder.TotalQuantity,
                ReceivedQuantity = purchaseOrder.ReceivedQuantity,
                OrderStatus = purchaseOrder.PurchaseOrderStatus.ToString(),
                SupplierID = purchaseOrder.Supplier.ID,
                SupplierName = purchaseOrder.Supplier.Name,
                SupplierAddress = purchaseOrder.Supplier.Address,
                SupplierEmail = purchaseOrder.Supplier.Email,
                SupplierPhone = purchaseOrder.Supplier.Phone,
                IsSupplierActive = purchaseOrder.Supplier.IsActive,
                RawMaterials = purchaseOrder.PurchaseOrderItems?.Select(x => new RawMaterialDetailsDTO
                {
                    ID = x.RawMaterialID,
                    Name = x.RawMaterial?.Name,
                    Quantity = x.Quantity,
                    Received = x.Received,
                    UnitPrice = x.UnitPrice,
                    Discount = x.Discount,
                    Tax = x.Tax,
                    Total = x.Total
                })
            } : null;
        }
    }
}