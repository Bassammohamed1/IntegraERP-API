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
    public class StocksService(IUnitOfWork unitOfWork, INotificationsService notificationsService, ILogger<StocksService> logger) : IStocksService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INotificationsService _notificationsService = notificationsService;
        private readonly ILogger<StocksService> _logger = logger;

        public async Task<Stock> GetByID(int id)
        {
            return await _unitOfWork.Stocks.Get(id);
        }

        public async Task<IEnumerable<Stock>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.Stocks.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<DatabaseOperationsResult> AddStock(CreateStockDTO data)
        {
            Stock? existingStock = null;

            if (data.ProductID.HasValue)
            {
                var existingProduct = await _unitOfWork.Products.Get(data.ProductID ?? 0);

                if (existingProduct is null)
                    return new DatabaseOperationsResult { Succeeded = false, Error = $"No product exist with id: {data.ProductID}" };

                existingStock = await _unitOfWork.Stocks.GetByPredicate(s => s.ProductID == data.ProductID);

                if (!existingProduct.IsActive)
                    existingProduct.IsActive = true;
            }
            else
            {
                var existingRawMaterial = await _unitOfWork.RawMaterials.Get(data.RawMaterialID ?? 0);

                if (existingRawMaterial is null)
                    return new DatabaseOperationsResult { Succeeded = false, Error = $"No raw material exist with id: {data.RawMaterialID}" };

                existingStock = await _unitOfWork.Stocks.GetByPredicate(s => s.RawMaterialID == data.RawMaterialID);

                if (!existingRawMaterial.IsActive)
                    existingRawMaterial.IsActive = true;
            }

            if (existingStock is not null)
            {

                existingStock.Quantity += data.Quantity;

                var stockMovementOne = new StockMovement
                {
                    MovementType = MovementType.stockIn,
                    MovementDate = DateTime.Now,
                    RawMaterialID = existingStock.RawMaterialID,
                    ProductID = existingStock.ProductID,
                    Quantity = existingStock.Quantity,
                    WarehouseID = existingStock.WarehouseID,
                    ReferenceNumber = data.ProductID is not null ? $"Inc P-{existingStock.ProductID}." : $"Inc RM-{existingStock.RawMaterialID}.",
                    Notes = data.ProductID is not null ? $"Increase quantity: {existingStock.Quantity} for product with id: {existingStock.ProductID}." : $"Increase quantity: {existingStock.Quantity} for raw material with id: {existingStock.RawMaterialID}."
                };

                var addedStockMovementOne = await _unitOfWork.StockMovements.Add(stockMovementOne);

                if (addedStockMovementOne is null)
                    return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };

                var resultOne = await _unitOfWork.Commit();

                return resultOne > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = existingStock } :
                    new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
            }

            var stock = new Stock
            {
                ProductID = data.ProductID,
                Quantity = data.Quantity,
                RawMaterialID = data.RawMaterialID,
                WarehouseID = data.WarehouseID,
                ReservedQuantity = data.ReservedQuantity
            };

            var addedStock = await _unitOfWork.Stocks.Add(stock);

            if (addedStock is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stock." };

            var stockMovementTwo = new StockMovement
            {
                MovementType = MovementType.stockIn,
                MovementDate = DateTime.Now,
                RawMaterialID = stock.RawMaterialID,
                ProductID = stock.ProductID,
                Quantity = stock.Quantity,
                WarehouseID = stock.WarehouseID,
                ReferenceNumber = data.ProductID is not null ? $"Inc P-{stock.ProductID}." : $"Inc RM-{stock.RawMaterialID}.",
                Notes = data.ProductID is not null ? $"Increase quantity: {stock.Quantity} for product with id: {stock.ProductID}." : $"Increase quantity: {stock.Quantity} for raw material with id: {stock.RawMaterialID}."
            };

            var addedStockMovementTwo = await _unitOfWork.StockMovements.Add(stockMovementTwo);

            if (addedStockMovementTwo is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };

            var resultTwo = await _unitOfWork.Commit();

            return resultTwo > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedStock } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
        }

        public async Task<DatabaseOperationsResult> AddStocks(List<CreateStockDTO> data)
        {
            var stockList = new List<Stock>();
            var stockMovementList = new List<StockMovement>();

            foreach (var item in data)
            {
                if (item.ProductID.HasValue)
                {
                    var existingProduct = await _unitOfWork.Products.Get(item.ProductID ?? 0);

                    if (existingProduct is null)
                        return new DatabaseOperationsResult { Succeeded = false, Error = $"No product exist with id: {item.ProductID}" };

                    if (!existingProduct.IsActive)
                        existingProduct.IsActive = true;
                }
                else
                {
                    var existingRawMaterial = await _unitOfWork.RawMaterials.Get(item.RawMaterialID ?? 0);

                    if (existingRawMaterial is null)
                        return new DatabaseOperationsResult { Succeeded = false, Error = $"No raw material exist with id: {item.RawMaterialID}" };

                    if (!existingRawMaterial.IsActive)
                        existingRawMaterial.IsActive = true;
                }

                var stock = new Stock
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    RawMaterialID = item.RawMaterialID,
                    WarehouseID = item.WarehouseID,
                    ReservedQuantity = item.ReservedQuantity
                };

                var stockMovement = new StockMovement
                {
                    MovementType = MovementType.stockIn,
                    MovementDate = DateTime.Now,
                    RawMaterialID = item.RawMaterialID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    WarehouseID = stock.WarehouseID,
                    ReferenceNumber = item.ProductID is not null ? $"Inc P-{stock.ProductID}." : $"Inc RM-{stock.RawMaterialID}.",
                    Notes = item.ProductID is not null ? $"Increase quantity: {stock.Quantity} for product with id: {stock.ProductID}." : $"Increase quantity: {stock.Quantity} for raw material with id: {stock.RawMaterialID}.",
                };

                stockList.Add(stock);
                stockMovementList.Add(stockMovement);
            }

            var addedStocks = await _unitOfWork.Stocks.Add(stockList);

            if (addedStocks is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stocks." };

            var addedStockMovements = await _unitOfWork.StockMovements.Add(stockMovementList);

            if (addedStockMovements is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stock movements." };

            var result = await _unitOfWork.Commit();

            return result > 0 ? new DatabaseOperationsResult { Succeeded = true } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
        }

        public async Task<DatabaseOperationsResult> UpdateStock(int id, CreateStockDTO data)
        {
            var stock = new Stock
            {
                ID = id,
                ProductID = data.ProductID,
                Quantity = data.Quantity,
                RawMaterialID = data.RawMaterialID,
                WarehouseID = data.WarehouseID,
                ReservedQuantity = data.ReservedQuantity
            };

            var updatedStock = _unitOfWork.Stocks.Update(stock);

            var result = await _unitOfWork.Commit();

            return updatedStock is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedStock } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating stock." };
        }

        public async Task<DatabaseOperationsResult> DeleteStock(int id)
        {
            var existingStock = await _unitOfWork.Stocks.Get(id);

            if (existingStock is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No stock exist with id: {id}." };

            var stockMovement = new StockMovement
            {
                MovementType = MovementType.StockOut,
                MovementDate = DateTime.Now,
                RawMaterialID = existingStock.RawMaterialID,
                ProductID = existingStock.ProductID,
                Quantity = existingStock.Quantity,
                WarehouseID = existingStock.WarehouseID,
                ReferenceNumber = existingStock.ProductID is not null ? $"Dec P-{existingStock.ProductID}." : $"Dec RM-{existingStock.RawMaterialID}.",
                Notes = existingStock.ProductID is not null ? $"Dencrease quantity: {existingStock.Quantity} for product with id: {existingStock.ProductID}." : $"Dencrease quantity: {existingStock.Quantity} for raw material with id: {existingStock.RawMaterialID}.",
            };

            var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

            if (addedStockMovement is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding stock movements." };

            if (existingStock.ProductID.HasValue)
            {
                var existingProduct = await _unitOfWork.Products.Get(existingStock.ProductID ?? 0);

                existingProduct.IsActive = false;

                var createdNotificationResult = await _notificationsService.CreateNotification(null, existingStock.ProductID, 2);

                if (!createdNotificationResult.Succeeded)
                    return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while creating notification for product." };
            }
            else
            {
                var existingRawMaterial = await _unitOfWork.RawMaterials.Get(existingStock.RawMaterialID ?? 0);

                existingRawMaterial.IsActive = false;

                var createdNotificationResult = await _notificationsService.CreateNotification(existingStock.RawMaterialID, null, 2);

                if (!createdNotificationResult.Succeeded)
                    return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
            }

            var deletedStock = _unitOfWork.Stocks.Delete(existingStock);

            if (deletedStock is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting stock." };

            var result = await _unitOfWork.Commit();

            return result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedStock } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
        }

        public async Task<StockDetailsDTO> GetProductStock(int productID)
        {
            var stock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == productID);

            return stock is not null ? new StockDetailsDTO
            {
                Quantity = stock.Quantity,
                ReservedQuantity = stock.ReservedQuantity,
                AvailableQuantity = stock.AvailableQuantity,
                ProductID = stock.ProductID,
                WarehouseID = stock.WarehouseID
            } : null;
        }

        public async Task<StockDetailsDTO> GetRawMaterialStock(int rawMaterialID)
        {
            var stock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterialID);

            return stock is not null ? new StockDetailsDTO
            {
                Quantity = stock.Quantity,
                ReservedQuantity = stock.ReservedQuantity,
                AvailableQuantity = stock.AvailableQuantity,
                RawMaterialID = stock.RawMaterialID,
                WarehouseID = stock.WarehouseID
            } : null;
        }

        public async Task<ProcessResult> ReserveStock(int productID, int quantity)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var product = await _unitOfWork.Products.Get(productID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exist with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {productID}." };
            }

            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == productID);

            if (productStock is null || productStock.AvailableQuantity == 0 || productStock.Quantity == 0)
            {
                _logger.LogError($"Process failed because no stock available for product with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No stock available for product with id: {productID}." };
            }

            if (quantity > productStock.AvailableQuantity || quantity + productStock.ReservedQuantity > productStock.Quantity)
            {
                _logger.LogError($"Process failed because reserved quantity is greater than available quantity.");

                return new ProcessResult { Succeeded = false, Error = $"Reserved quantity is greater than available quantity." };
            }

            productStock.ReservedQuantity += quantity;

            if (productStock.AvailableQuantity == 0)
                product.IsActive = false;

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error ouccurred while saving operations in db.");

                return new ProcessResult { Succeeded = false, Error = "An error ouccurred while saving operations in db." };
            }
        }

        public async Task<ProcessResult> ReleaseReservedStock(int productID, int quantity)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var product = await _unitOfWork.Products.Get(productID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exist with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {productID}." };
            }

            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == productID);

            if (productStock is null || productStock.ReservedQuantity == 0 || productStock.Quantity == 0)
            {
                _logger.LogError($"Process failed because no reserved stock available for product with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No reserved stock available for product with id: {productID}." };
            }

            if (quantity > productStock.ReservedQuantity)
            {
                _logger.LogError($"Process failed because released quantity is greater than reserved quantity.");

                return new ProcessResult { Succeeded = false, Error = $"Released quantity is greater than reserved quantity." };
            }

            productStock.ReservedQuantity -= quantity;

            if (!product.IsActive)
                product.IsActive = true;

            var result = await _unitOfWork.Commit();

            if (result > 0) return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error ouccurred while saving operations in db.");

                return new ProcessResult { Succeeded = false, Error = "An error ouccurred while saving operations in db." };
            }
        }

        public async Task<ProcessResult> AdjustProductStock(int productID, int quantity, bool increase, string reason)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var product = await _unitOfWork.Products.Get(productID);

            if (product is null)
            {
                _logger.LogError($"Process failed because no product exist with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product exist with id: {productID}." };
            }

            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == productID);

            if (productStock is null)
            {
                _logger.LogError($"Process failed because no stock available for product with id: {productID}.");

                return new ProcessResult { Succeeded = false, Error = $"No stock available for product with id: {productID}." };
            }

            if (increase)
            {
                productStock.Quantity += quantity;

                if (!product.IsActive)
                    product.IsActive = true;
            }
            else
            {
                if (quantity > productStock.AvailableQuantity)
                {
                    _logger.LogError("Process failed because decreased quantity shouldn't be greater than avaliable quantity.");

                    return new ProcessResult { Succeeded = false, Error = "Decreased quantity shouldn't be greater than avaliable quantity." };
                }

                productStock.Quantity -= quantity;

                if (productStock.AvailableQuantity == 0)
                {
                    product.IsActive = false;

                    var createdNotificationResult = await _notificationsService.CreateNotification(null, product.ID, 2);

                    if (!createdNotificationResult.Succeeded)
                    {
                        _logger.LogError("Process failed because something went wrong while creating notification for product.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for product." };
                    }
                }
            }

            var stockMovement = new StockMovement
            {
                MovementType = increase ? MovementType.stockIn : MovementType.StockOut,
                MovementDate = DateTime.Now,
                ProductID = productID,
                Quantity = quantity,
                WarehouseID = productStock.WarehouseID,
                ReferenceNumber = $"Adj P-{productID}",
                Notes = $"Adjust quantity: {quantity} for product with id: {productID} for {reason}",
            };

            var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

            if (addedStockMovement is null)
            {
                _logger.LogError("Process failed because something went wrong while adding stock movement.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error ouccurred while saving the operation in db.");

                return new ProcessResult { Succeeded = false, Error = "An error ouccurred while saving the operation in db." };
            }
        }

        public async Task<ProcessResult> AdjustRawMaterialStock(int rawMaterialID, int quantity, bool increase, string reason)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var rawMaterial = await _unitOfWork.RawMaterials.Get(rawMaterialID);

            if (rawMaterial is null)
            {
                _logger.LogError($"Process failed because no raw material exist with id: {rawMaterialID}.");

                return new ProcessResult { Succeeded = false, Error = $"No raw material exist with id: {rawMaterialID}." };
            }

            var rawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterialID);

            if (rawMaterialStock is null)
            {
                _logger.LogError($"Process failed because no stock available for raw material with id: {rawMaterialID}.");

                return new ProcessResult { Succeeded = false, Error = $"No stock available for raw material with id: {rawMaterialID}." };
            }

            if (increase)
                rawMaterialStock.Quantity += quantity;

            else
            {
                if (quantity > rawMaterialStock.AvailableQuantity)
                {
                    _logger.LogError("Process failed because decreased quantity shouldn't be greater than avaliable quantity.");

                    return new ProcessResult { Succeeded = false, Error = "Decreased quantity shouldn't be greater than avaliable quantity." };
                }

                rawMaterialStock.Quantity -= quantity;

                if (rawMaterialStock.AvailableQuantity < rawMaterial.MinimumStockLevel)
                {
                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 1);

                    if (!createdNotificationResult.Succeeded)
                    {
                        _logger.LogError("Process failed because something went wrong while creating notification for raw material.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                    }
                }

                if (rawMaterialStock.AvailableQuantity == 0)
                {
                    rawMaterial.IsActive = false;

                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 2);

                    if (!createdNotificationResult.Succeeded)
                    {
                        _logger.LogError("Process failed because something went wrong while creating notification for raw material.");

                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                    }
                }
            }

            var stockMovement = new StockMovement
            {
                MovementType = increase ? MovementType.stockIn : MovementType.StockOut,
                MovementDate = DateTime.Now,
                RawMaterialID = rawMaterialID,
                Quantity = quantity,
                WarehouseID = rawMaterialStock.WarehouseID,
                ReferenceNumber = $"Adj RM-{rawMaterialID}",
                Notes = $"Adjust quantity: {quantity} for raw material with id: {rawMaterialID} for {reason}",
            };

            var addedStockMovement = await _unitOfWork.StockMovements.Add(stockMovement);

            if (addedStockMovement is null)
            {
                _logger.LogError("Process failed because something went wrong while adding stock movement.");

                return new ProcessResult { Succeeded = false, Error = "Something went wrong while adding stock movement." };
            }

            var result = await _unitOfWork.Commit();

            if (result > 0) return new ProcessResult { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error ouccurred while saving the operation in db.");

                return new ProcessResult { Succeeded = false, Error = "An error ouccurred while saving the operation in db." };
            }
        }

        public async Task<ProcessResult> CheckMaterialAvailability(int productionOrderID)
        {
            _logger.LogInformation("CheckMaterialAvailability method running.");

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
                _logger.LogError($"Process failed because no product BOM exists with id: {existingProductionOrder.ProductID}.");

                return new ProcessResult { Succeeded = false, Error = $"No product BOM exists with id: {existingProductionOrder.ProductID}." };
            }

            var rawMaterialsIDsWithQuantities = productBOM.BillOfMaterialItems
                .Select(bomi => new
                {
                    ID = bomi.RawMaterialID,
                    Quantiy = bomi.Quantity
                });

            foreach (var rawMaterial in rawMaterialsIDsWithQuantities)
            {
                var totalProductionQuantity = existingProductionOrder.Quantity * rawMaterial.Quantiy;

                var rawMaterialStockQuantity = (await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterial.ID)).AvailableQuantity;

                if (totalProductionQuantity > rawMaterialStockQuantity)
                {
                    _logger.LogError($"Process failed because no quantity avaliable for raw material with id: {rawMaterial.ID} avaliable: {rawMaterialStockQuantity} needed quantity:{totalProductionQuantity}.");

                    return new ProcessResult { Succeeded = false, Error = $"No quantity avaliable for raw material with id: {rawMaterial.ID} avaliable: {rawMaterialStockQuantity} needed quantity:{totalProductionQuantity}." };
                }
            }

            return new ProcessResult { Succeeded = true };
        }
    }
}
