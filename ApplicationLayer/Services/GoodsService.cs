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
    public class GoodsService(IUnitOfWork unitOfWork, IJournalEntriesService journalEntriesService, ILogger<GoodsService> logger) : IGoodsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<GoodsService> _logger = logger;

        public async Task<ProcessResult> ReceiveGoods(int purchaseOrderID, int rawMaterialID, int quantity)
        {
            _logger.LogInformation("ReceiveGoods method running.");

            var existingPurchasOrder = await _unitOfWork.PurchaseOrders.Get(purchaseOrderID, nameof(Dependencies.PurchaseOrderItems));

            if (existingPurchasOrder is null)
            {
                _logger.LogError($"Process failed because no purchase order exist with id: {purchaseOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No purchase order exist with id: {purchaseOrderID}." };
            }

            if (existingPurchasOrder.PurchaseOrderStatus == PurchaseOrderStatus.Pending || existingPurchasOrder.PurchaseOrderStatus == PurchaseOrderStatus.Cancelled)
            {
                _logger.LogError($"Process failed because purcahse order still pending or may be cancelled.");

                return new ProcessResult { Succeeded = false, Error = $"Purcahse order still pending or may be cancelled." };
            }

            var rawMaterial = existingPurchasOrder.PurchaseOrderItems.FirstOrDefault(poi => poi.RawMaterialID == rawMaterialID);

            if (rawMaterial is null)
            {
                _logger.LogError($"Process failed because no purchase order exist has a raw material with id: {rawMaterialID}.");

                return new ProcessResult { Succeeded = false, Error = $"No purchase order exist has a raw material with id: {rawMaterialID}." };
            }

            var warehouse = await _unitOfWork.Warehouses.GetByPredicate(x => x.Name == WarehousesNames.MainWarehouse);

            if (warehouse is null)
            {
                _logger.LogError($"Process failed because no warehouse exist with name: {WarehousesNames.MainWarehouse}.");

                return new ProcessResult { Succeeded = false, Error = $"No warehouse exist with name: {WarehousesNames.MainWarehouse}." };
            }

            if (existingPurchasOrder.ReceivedQuantity + quantity > existingPurchasOrder.TotalQuantity || rawMaterial.Received + quantity > rawMaterial.Quantity)
            {
                _logger.LogError("Process failed because quantity is biger than the required.");

                return new ProcessResult { Succeeded = false, Error = "Quantity is biger than the required." };
            }

            var existingPayment = await _unitOfWork.Payments.GetByPredicate(p => p.SupplierID == existingPurchasOrder.SupplierID);

            if (existingPayment is null)
            {
                _logger.LogError($"Process failed because no payment for supplier id: {existingPurchasOrder.SupplierID}.");

                return new ProcessResult { Succeeded = false, Error = $"No payment for supplier id: {existingPurchasOrder.SupplierID}." };
            }

            if (existingPayment.PaymentMethod == PaymentMethods.CashOnDeleviery)
            {
                existingPayment.PaymentStatus = PaymentStatus.Completed;

                var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                {
                    new CreateJournalEntryLineDTO
                    {
                        AccountID = 1,
                        Credit = existingPayment.Amount,
                        Debit = 0
                    },
                    new CreateJournalEntryLineDTO
                    {
                        AccountID = 4,
                        Credit = 0,
                        Debit = existingPayment.Amount
                    }
                };

                var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

                if (!createJournalEntryResult.Succeeded)
                {
                    _logger.LogError(createJournalEntryResult.Error);

                    return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                }
            }

            rawMaterial.Received += quantity;

            existingPurchasOrder.ReceivedQuantity += quantity;

            if (existingPurchasOrder.ReceivedQuantity == existingPurchasOrder.TotalQuantity)
                existingPurchasOrder.PurchaseOrderStatus = PurchaseOrderStatus.Received;
            else
                existingPurchasOrder.PurchaseOrderStatus = PurchaseOrderStatus.PartiallyReceived;

            var stock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterialID);

            if (stock is null)
            {
                var newStock = new Stock
                {
                    Quantity = quantity,
                    RawMaterialID = rawMaterialID,
                    WarehouseID = warehouse.ID,
                };

                var addedStock = await _unitOfWork.Stocks.Add(newStock);

                if (addedStock is null)
                {
                    _logger.LogError("Process failed because Something went wrong while adding stock.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock." };
                }
            }
            else
            {
                stock.Quantity += quantity;
            }

            var stockMovement = new StockMovement
            {
                Quantity = quantity,
                MovementType = MovementType.stockIn,
                ReferenceNumber = $"SIN RM-{rawMaterialID}",
                Notes = $"Adding quantity: {quantity} for a raw material with id: {rawMaterialID}",
                RawMaterialID = rawMaterialID,
                WarehouseID = warehouse.ID
            };

            var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

            if (addedStockMovement is null)
            {
                _logger.LogError("Process failed because something went wrong while adding stock movement.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
            }

            var goodsRecieved = new GoodsReceipt
            {
                Notes = $"Goods of purchase order: {purchaseOrderID} has been recieved.",
                GoodsReceiptStatus = GoodsReceiptStatus.Completed,
                PurchaseOrderID = purchaseOrderID,
                ReceiptDate = DateOnly.FromDateTime(DateTime.Now),
                WarehouseID = warehouse.ID
            };

            var addedGoodsRecieved = await _unitOfWork.GoodsReceipts.Add(goodsRecieved);

            if (addedGoodsRecieved is null)
            {
                _logger.LogError("Process failed because something went wrong while adding goods receipt.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding goods receipt." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error ouccred while saving the operations in db.");

                return new ProcessResult { Succeeded = false, Error = "An error ouccred while saving the operations in db." };
            }
        }
    }
}