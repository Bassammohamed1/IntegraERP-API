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
    public class MaterialsConsumptionService(IUnitOfWork unitOfWork, IJournalEntriesService journalEntriesService, IStocksService stocksService, INotificationsService notificationsService, ILogger<MaterialsConsumptionService> logger) : IMaterialsConsumptionService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly IStocksService _stocksService = stocksService;
        private readonly INotificationsService _notificationsService = notificationsService;
        private readonly ILogger<MaterialsConsumptionService> _logger = logger;

        public async Task<ProcessResult> ConsumeMaterials(int productionOrderID)
        {
            _logger.LogInformation("ConsumeMaterials method running.");

            var existingProductionOrder = await _unitOfWork.ProductionOrders.Get(productionOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no production order exists with id: {productionOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order exists with id: {productionOrderID}." };
            }

            var product = await _unitOfWork.Products.Get(existingProductionOrder.ProductID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exists with id: {existingProductionOrder.ProductID}." };
            }

            var productBOM = await _unitOfWork.BillOfMaterials.GetByPredicate(bom => bom.ProductID == existingProductionOrder.ProductID, nameof(Dependencies.BillOfMaterialItems));

            if (productBOM is null)
            {
                _logger.LogError($"Process failed because no product bill of material exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product bill of material exists with id: {existingProductionOrder.ProductID}." };
            }

            var rawMaterialAvaliabilityResult = await _stocksService.CheckMaterialAvailability(productionOrderID);

            if (!rawMaterialAvaliabilityResult.Succeeded)
            {
                _logger.LogError(rawMaterialAvaliabilityResult.Error);

                return new ProcessResult { Succeeded = false, Error = rawMaterialAvaliabilityResult.Error };
            }

            var rawMaterialsIDsWithQuantities = productBOM.BillOfMaterialItems
                    .Select(bomi => new
                    {
                        ID = bomi.RawMaterialID,
                        Quantiy = bomi.Quantity
                    });

            foreach (var rawMaterial in rawMaterialsIDsWithQuantities)
            {
                var existingRawMaterial = await _unitOfWork.RawMaterials.Get(rawMaterial.ID);

                if (existingRawMaterial is null)
                {
                    _logger.LogError($"Process failed because no raw material exist with id: {rawMaterial.ID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No raw material exist with id: {rawMaterial.ID}." };
                }

                var rawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterial.ID);

                if (rawMaterialStock is null)
                {
                    _logger.LogError($"Process failed because no stock avaliable for raw material with id: {rawMaterial.ID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No stock avaliable for raw material with id: {rawMaterial.ID}." };
                }

                rawMaterialStock.Quantity -= existingProductionOrder.Quantity * rawMaterial.Quantiy;

                if (rawMaterialStock.AvailableQuantity == 0)
                {
                    existingRawMaterial.IsActive = false;

                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 2);

                    if (!createdNotificationResult.Succeeded)
                    {
                        _logger.LogError("Process failed because something went wrong while creating notification for raw material.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                    }
                }

                if (rawMaterialStock.AvailableQuantity < existingRawMaterial.MinimumStockLevel)
                {
                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 1);

                    if (!createdNotificationResult.Succeeded)
                    {
                        _logger.LogError("Process failed because something went wrong while creating notification for raw material.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                    }
                }

                var materialConsumption = new MaterialConsumption
                {
                    Quantity = existingProductionOrder.Quantity * rawMaterial.Quantiy,
                    ConsumptionDate = DateOnly.FromDateTime(DateTime.Now),
                    Notes = $"Consume {existingProductionOrder.Quantity * rawMaterial.Quantiy} from raw material id: {rawMaterial.ID} for production order id: {existingProductionOrder.ID}.",
                    RawMaterialID = rawMaterial.ID,
                    ProductionOrderID = existingProductionOrder.ID,
                    WarehouseID = rawMaterialStock.WarehouseID
                };

                var addedMaterialConsumption = await _unitOfWork.MaterialsConsumption.Add(materialConsumption);

                if (addedMaterialConsumption is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding material consumption.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding material consumption." };
                }

                var stockMovement = new StockMovement
                {
                    Quantity = existingProductionOrder.Quantity * rawMaterial.Quantiy,
                    ReferenceNumber = $"SOUT RM-{rawMaterial.ID}",
                    MovementType = MovementType.StockOut,
                    MovementDate = DateTime.Now,
                    Notes = $"Deduce {existingProductionOrder.Quantity * rawMaterial.Quantiy} from raw material id: {rawMaterial.ID} for production order id: {existingProductionOrder.ID}.",
                    RawMaterialID = rawMaterial.ID,
                    WarehouseID = rawMaterialStock.WarehouseID
                };

                var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

                if (addedStockMovement is null)
                {
                    _logger.LogError("Process failed because something went wrong while adding stock movement.");

                    return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
                }

                var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
                {
                    new CreateJournalEntryLineDTO
                    {
                        AccountID = 11,
                        Credit =  0,
                        Debit = ( existingProductionOrder.Quantity * rawMaterial.Quantiy ) * existingRawMaterial.PurchasePrice
                    },
                    new CreateJournalEntryLineDTO
                    {
                        AccountID = 3,
                        Credit = ( existingProductionOrder.Quantity * rawMaterial.Quantiy ) * existingRawMaterial.PurchasePrice ,
                        Debit = 0
                    }
                };

                var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

                if (!createJournalEntryResult.Succeeded)
                {
                    _logger.LogError(createJournalEntryResult.Error);

                    return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
                }
            }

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