using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;

namespace ApplicationLayer.Features.StockAlerts
{
    public class CheckStockAlerts(IUnitOfWork unitOfWork, INotificationsService notificationsService)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INotificationsService _notificationsService = notificationsService;

        public async Task<ProcessResult> CheckItemsStock()
        {
            var products = await _unitOfWork.Products.GetAll();


            foreach (var product in products)
            {
                var productStock = await _unitOfWork.Stocks.GetByPredicate(s => s.ProductID == product.ID);

                if (productStock is null)
                    return new ProcessResult { Succeeded = false, Error = $"No stock avaliable for product with id: {product.ID}." };

                if (productStock.AvailableQuantity == 0)
                {
                    product.IsActive = false;

                    var createdNotificationResult = await _notificationsService.CreateNotification(null, product.ID, 2);

                    if (!createdNotificationResult.Succeeded)
                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for product." };
                }
            }

            var rawMaterials = await _unitOfWork.RawMaterials.GetAll();

            foreach (var rawMaterial in rawMaterials)
            {
                var rawMaterialStock = await _unitOfWork.Stocks.GetByPredicate(s => s.RawMaterialID == rawMaterial.ID);

                if (rawMaterialStock is null)
                    return new ProcessResult { Succeeded = false, Error = $"No stock avaliable for raw material with id: {rawMaterial.ID}." };

                if (rawMaterialStock.AvailableQuantity == 0)
                {
                    rawMaterial.IsActive = false;

                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 2);

                    if (!createdNotificationResult.Succeeded)
                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                }

                if (rawMaterial.MinimumStockLevel >= rawMaterialStock.AvailableQuantity)
                {
                    var createdNotificationResult = await _notificationsService.CreateNotification(rawMaterial.ID, null, 1);

                    if (!createdNotificationResult.Succeeded)
                        return new ProcessResult { Succeeded = false, Error = "Something went wrong while creating notification for raw material." };
                }
            }

            var result = await _unitOfWork.Commit();

            return result > 0 ? new ProcessResult { Succeeded = true }
               : new ProcessResult { Succeeded = false, Error = "Something went wrong while saving the operations in db." };
        }
    }
}
