using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class BOMsService(IUnitOfWork unitOfWork) : IBOMsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<BillOfMaterial> GetByID(int id)
        {
            return await _unitOfWork.BillOfMaterials.Get(id);
        }

        public async Task<IEnumerable<BillOfMaterial>> GetAll(int pageNumber, int pageSize)
        {
            return await _unitOfWork.BillOfMaterials.GetAll(pageNumber, pageSize, new List<Filter>(), null, null);
        }

        public async Task<DatabaseOperationsResult> AddBillOfMaterial(CreateBillOfMaterialDTO data)
        {
            var billOfMaterial = new BillOfMaterial
            {
                ProductID = data.ProductID,
                Quantity = data.Quantity,
                IsActive = data.IsActive,
                Version = data.Version
            };

            var addedBillOfMaterial = await _unitOfWork.BillOfMaterials.Add(billOfMaterial);

            var result = await _unitOfWork.Commit();

            return addedBillOfMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedBillOfMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding bill of material." };
        }

        public async Task<DatabaseOperationsResult> AddBillOfMaterials(List<CreateBillOfMaterialDTO> data)
        {
            var entityList = new List<BillOfMaterial>();

            foreach (var item in data)
            {
                var billOfMaterial = new BillOfMaterial
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    IsActive = item.IsActive,
                    Version = item.Version
                };

                entityList.Add(billOfMaterial);
            }

            var addedBillOfMaterials = await _unitOfWork.BillOfMaterials.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedBillOfMaterials is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedBillOfMaterials } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding bill of materials." };
        }

        public async Task<DatabaseOperationsResult> UpdateBillOfMaterial(int id, CreateBillOfMaterialDTO data)
        {
            var billOfMaterial = new BillOfMaterial
            {
                ID = id,
                ProductID = data.ProductID,
                Quantity = data.Quantity,
                IsActive = data.IsActive,
                Version = data.Version
            };

            var updatedBillOfMaterial = _unitOfWork.BillOfMaterials.Update(billOfMaterial);

            var result = await _unitOfWork.Commit();

            return updatedBillOfMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedBillOfMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating bill of material." };
        }

        public async Task<DatabaseOperationsResult> DeleteBillOfMaterial(int id)
        {
            var existingBillOfMaterial = await _unitOfWork.BillOfMaterials.Get(id);

            if (existingBillOfMaterial is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No bill of material exist with id: {id}." };

            var deletedBillOfMaterial = _unitOfWork.BillOfMaterials.Delete(existingBillOfMaterial);

            var result = await _unitOfWork.Commit();

            return deletedBillOfMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedBillOfMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting." };
        }
    }
}
