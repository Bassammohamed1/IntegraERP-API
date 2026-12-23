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
    public class ProductionOrdersService(IUnitOfWork unitOfWork, IJournalEntriesService journalEntriesService, ILogger<ProductionOrdersService> logger) : IProductionOrdersService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<ProductionOrdersService> _logger = logger;

        public async Task<IEnumerable<ProductionOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.ProductionOrders.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> CreateProductionOrder(int productID, int quantity)
        {
            _logger.LogInformation("CreateProductionOrder method running.");

            var product = await _unitOfWork.Products.Get(productID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exists with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exists with id: {productID}." };
            }

            var finishedGoodsWarehouse = await _unitOfWork.Warehouses.GetByPredicate(x => x.Name == WarehousesNames.FinishedGoodsWarehouse);

            if (finishedGoodsWarehouse is null)
            {
                _logger.LogError($"Process failed because no warehouse exist with name: {WarehousesNames.FinishedGoodsWarehouse}.");

                return new ProcessResult { Succeeded = false, Error = $"No warehouse exist with name: {WarehousesNames.FinishedGoodsWarehouse}." };
            }

            var productionOrder = new ProductionOrder
            {
                Quantity = quantity,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                ProductionOrderStatus = ProductionOrderStatus.Planned,
                Notes = $"Creating production order for product {productID}, quantity: {quantity}.",
                ProductID = productID,
                WarehouseID = finishedGoodsWarehouse.ID
            };

            var addedProductionOrder = await _unitOfWork.ProductionOrders.Add(productionOrder);

            if (addedProductionOrder is null)
            {
                _logger.LogError($"Process failed because something went wrong while adding production order.");

                return new ProcessResult { Succeeded = false, Error = $"Something went wrong while adding production order." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0) return
                   new ProcessResult
                   {
                       Succeeded = true,
                       Model = new
                       {
                           ID = addedProductionOrder.ID,
                           OrderNumber = addedProductionOrder.OrderNumber,
                           Quantity = addedProductionOrder.Quantity,
                           OrderDate = addedProductionOrder.OrderDate,
                           ProductionOrderStatus = addedProductionOrder.ProductionOrderStatus.ToString(),
                           Notes = addedProductionOrder.Notes,
                           ProductID = addedProductionOrder.ProductID,
                           WarehouseID = addedProductionOrder.WarehouseID
                       }
                   };
            else
            {
                _logger.LogError("Process failed because something went wrong while saving the operation in db.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operation in db." };
            }
        }

        public async Task<ProcessResult> StartProduction(int productionOrderID)
        {
            _logger.LogInformation("StartProduction method running.");

            var existingProductionOrder = await _unitOfWork.ProductionOrders.Get(productionOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no production order exists with id: {productionOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order exists with id: {productionOrderID}." };
            }

            if (existingProductionOrder.ProductionOrderStatus != ProductionOrderStatus.Planned)
            {
                _logger.LogError($"Process failed because no production order with id: {productionOrderID} is pending order is {existingProductionOrder.ProductionOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order with id: {productionOrderID} is pending order is {existingProductionOrder.ProductionOrderStatus.ToString()}." };
            }

            var product = await _unitOfWork.Products.Get(existingProductionOrder.ProductID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exists with id: {existingProductionOrder.ProductID}." };
            }

            existingProductionOrder.StartDate = DateOnly.FromDateTime(DateTime.Now);
            existingProductionOrder.Notes = $"{existingProductionOrder.Notes} \rStarted production at: {DateTime.Now}.";
            existingProductionOrder.ProductionOrderStatus = ProductionOrderStatus.InProgress;

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because something went wrong while saving the operations in db.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
            }
        }

        public async Task<ProcessResult> CompleteProduction(int productionOrderID)
        {
            _logger.LogInformation("CompleteProduction method running.");

            var existingProductionOrder = await _unitOfWork.ProductionOrders.Get(productionOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no production order exists with id: {productionOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order exists with id: {productionOrderID}." };
            }

            if (existingProductionOrder.ProductionOrderStatus != ProductionOrderStatus.InProgress)
            {
                _logger.LogError($"Process failed because no production order with id: {existingProductionOrder.ProductID} is inprogress order is {existingProductionOrder.ProductionOrderStatus.ToString()}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order with id: {existingProductionOrder.ProductID} is inprogress order is {existingProductionOrder.ProductionOrderStatus.ToString()}." };
            }

            var product = await _unitOfWork.Products.Get(existingProductionOrder.ProductID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exists with id: {existingProductionOrder.ProductID}." };
            }

            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == existingProductionOrder.ProductID);

            if (productStock is null)
            {
                _logger.LogError($"Process failed because no product stock avilable for product with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product stock avilable for product with id: {existingProductionOrder.ProductID}." };
            }

            existingProductionOrder.CompletionDate = DateOnly.FromDateTime(DateTime.Now);
            existingProductionOrder.Notes = $"{existingProductionOrder.Notes} \rCompleted production at: {DateTime.Now}.";
            existingProductionOrder.ProducedQuantity = existingProductionOrder.Quantity;
            existingProductionOrder.ProductionOrderStatus = ProductionOrderStatus.Completed;
            productStock.Quantity += existingProductionOrder.Quantity;

            if (!product.IsActive)
                product.IsActive = true;

            var productionPutput = new ProductionOutput
            {
                Quantity = existingProductionOrder.Quantity,
                ProductionDate = DateOnly.FromDateTime(DateTime.Now),
                ProductionOrderID = existingProductionOrder.ID,
                ProductID = existingProductionOrder.ProductID,
                WarehouseID = existingProductionOrder.WarehouseID
            };

            var addedProductionOutput = await _unitOfWork.ProductionOutputs.Add(productionPutput);

            if (addedProductionOutput is null)
            {
                _logger.LogError($"Process failed because something went wrong while adding production output.");

                return new ProcessResult { Succeeded = false, Error = $"Something went wrong while adding production output." };
            }

            var journalEntryLinesDTO = new List<CreateJournalEntryLineDTO>
            {
                new CreateJournalEntryLineDTO
                {
                    AccountID = 11,
                    Credit =  existingProductionOrder.Quantity * product.SellingPrice,
                    Debit = 0
                },
                new CreateJournalEntryLineDTO
                {
                    AccountID = 3,
                    Credit = 0,
                    Debit = existingProductionOrder.Quantity * product.SellingPrice
                }
            };

            var createJournalEntryResult = await _journalEntriesService.CreateJournalEntry(null, journalEntryLinesDTO);

            if (!createJournalEntryResult.Succeeded)
            {
                _logger.LogError(createJournalEntryResult.Error);

                return new ProcessResult { Succeeded = false, Error = createJournalEntryResult.Error };
            }

            var stockMovement = new StockMovement
            {
                MovementType = MovementType.stockIn,
                MovementDate = DateTime.Now,
                ProductID = existingProductionOrder.ProductID,
                Quantity = existingProductionOrder.Quantity,
                WarehouseID = existingProductionOrder.WarehouseID,
                ReferenceNumber = $"Inc P-{existingProductionOrder.ID}",
                Notes = $"Increase quantity: {existingProductionOrder.Quantity} for product with id: {existingProductionOrder.ProductID}.",
            };

            var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

            if (addedStockMovement is null)
            {
                _logger.LogError("Process failed because something went wrong while adding stock movement.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult
                {
                    Succeeded = true,
                    Model = new
                    {
                        ID = addedProductionOutput.ID,
                        Quantity = addedProductionOutput.Quantity,
                        ProductionDate = addedProductionOutput.ProductionDate,
                        ProductionOrderID = addedProductionOutput.ProductionOrderID,
                        ProductID = addedProductionOutput.ProductID,
                        WarehouseID = addedProductionOutput.WarehouseID
                    }
                };
            else
            {
                _logger.LogError("Process failed because something went wrong while saving the operations in db.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
            }
        }

        public async Task<ProcessResult> CancelProductionOrder(int productionOrderID)
        {
            _logger.LogInformation("CancelProductionOrder method running.");

            var existingProductionOrder = await _unitOfWork.ProductionOrders.Get(productionOrderID);

            if (existingProductionOrder is null)
            {
                _logger.LogError($"Process failed because no production order exists with id: {productionOrderID}.");

                return new ProcessResult { Succeeded = false, Error = $"No production order exists with id: {productionOrderID}." };
            }

            if (existingProductionOrder.ProductionOrderStatus == ProductionOrderStatus.Cancelled)
            {
                _logger.LogError($"Process failed because production order with id: {existingProductionOrder.ProductID} is already cancelled.");

                return new ProcessResult { Succeeded = false, Error = $"Production order with id: {existingProductionOrder.ProductID} is already cancelled." };
            }

            var product = await _unitOfWork.Products.Get(existingProductionOrder.ProductID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exists with id: {existingProductionOrder.ProductID}." };
            }

            if (existingProductionOrder.ProductionOrderStatus == ProductionOrderStatus.InProgress)
            {
                var productionOrderMaterialConsumption = await _unitOfWork.MaterialsConsumption.GetAllByPredicate(mc => mc.ProductionOrderID == productionOrderID);

                if (productionOrderMaterialConsumption.Any())
                {
                    var deletedMaterialConsumption = _unitOfWork.MaterialsConsumption.Delete(productionOrderMaterialConsumption);

                    if (!deletedMaterialConsumption.Any())
                    {
                        _logger.LogError("Process failed because something went wrong while deleting material consumption.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while deleting material consumption." };
                    }

                    foreach (var matertial in productionOrderMaterialConsumption)
                    {
                        var rawMaterial = await _unitOfWork.RawMaterials.Get(matertial.RawMaterialID);

                        if (rawMaterial is null)
                        {
                            _logger.LogError($"Process failed because no raw material exist with id: {matertial.RawMaterialID}.");

                            return new ProcessResult { Succeeded = false, Error = $"No raw material exist with id: {matertial.RawMaterialID}." };
                        }

                        var rawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == matertial.RawMaterialID);

                        if (rawMaterialStock is null)
                        {
                            _logger.LogError($"Process failed because no stock avaliable for raw material with id: {matertial.RawMaterialID}");

                            return new ProcessResult { Succeeded = false, Error = $"No stock avaliable for raw material with id: {matertial.RawMaterialID}" };
                        }

                        rawMaterialStock.Quantity += matertial.Quantity;

                        if (!rawMaterial.IsActive)
                            rawMaterial.IsActive = true;

                        var stockMovement = new StockMovement
                        {
                            MovementType = MovementType.stockIn,
                            MovementDate = DateTime.Now,
                            RawMaterialID = rawMaterial.ID,
                            Quantity = matertial.Quantity,
                            WarehouseID = rawMaterialStock.WarehouseID,
                            ReferenceNumber = $"Inc RM-{rawMaterial.ID}",
                            Notes = $"Increase quantity: {matertial.Quantity} for raw material with id: {rawMaterial.ID}.",
                        };

                        var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

                        if (addedStockMovement is null)
                        {
                            _logger.LogError("Process failed because something went wrong while adding stock movement.");

                            return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
                        }
                    }
                }
            }

            existingProductionOrder.Notes = $"{existingProductionOrder.Notes} \rCancelled at {DateTime.Now}.";
            existingProductionOrder.ProductionOrderStatus = ProductionOrderStatus.Cancelled;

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
