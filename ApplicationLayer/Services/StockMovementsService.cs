using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class StockMovementsService(IUnitOfWork unitOfWork) : IStockMovementsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<IEnumerable<StockMovement>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.StockMovements.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<ProcessResult> GetProductStockMovements(int productID)
        {
            var productStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.ProductID == productID);

            if (productStock is null)
                return new ProcessResult { Succeeded = false, Error = $"No stock available for product with id: {productID}." };

            var productStockMovements = (await _unitOfWork.StockMovements.GetAllByPredicate(sm => sm.ProductID == productID))
                .Select(psm => new
                {
                    ID = psm.ID,
                    Quantity = psm.Quantity,
                    MovementType = psm.MovementType.ToString(),
                    ReferenceNumber = psm.ReferenceNumber,
                    Notes = psm.Notes,
                    MovementDate = psm.MovementDate,
                    ProductID = psm.ProductID,
                    WarehouseID = psm.WarehouseID
                });

            return new ProcessResult
            {
                Succeeded = true,
                Model = productStockMovements
            };
        }

        public async Task<ProcessResult> GetRawMaterialStockMovements(int rawMaterialID)
        {
            var rawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(sm => sm.RawMaterialID == rawMaterialID);

            if (rawMaterialStock is null)
                return new ProcessResult { Succeeded = false, Error = $"No stock available for product with id: {rawMaterialID}." };

            var rawMaterialStockMovements = (await _unitOfWork.StockMovements.GetAllByPredicate(sm => sm.RawMaterialID == rawMaterialID))
                .Select(rmsm => new
                {
                    ID = rmsm.ID,
                    Quantity = rmsm.Quantity,
                    MovementType = rmsm.MovementType.ToString(),
                    ReferenceNumber = rmsm.ReferenceNumber,
                    Notes = rmsm.Notes,
                    MovementDate = rmsm.MovementDate,
                    RawMaterialID = rmsm.RawMaterialID,
                    WarehouseID = rmsm.WarehouseID
                });


            return new ProcessResult
            {
                Succeeded = true,
                Model = rawMaterialStockMovements
            };
        }
    }
}
