using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class RawMaterialsService(IUnitOfWork unitOfWork) : IRawMaterialsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<RawMaterial> GetByID(int id)
        {
            return await _unitOfWork.RawMaterials.Get(id);
        }

        public async Task<RawMaterial> GetByName(string name)
        {
            return await _unitOfWork.RawMaterials.GetByPredicate(x => x.Name == name);
        }

        public async Task<IEnumerable<RawMaterial>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.RawMaterials.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<DatabaseOperationsResult> AddRawMaterial(CreateRawMaterialDTO data)
        {
            var rawMaterial = new RawMaterial
            {
                Name = data.Name,
                Description = data.Description,
                IsActive = data.IsActive,
                CategoryID = data.CategoryID,
                MinimumStockLevel = data.MinimumStockLevel,
                PurchasePrice = data.PurchasePrice,
                UnitOfMeasure = data.UnitOfMeasure
            };

            var addedRawMaterial = await _unitOfWork.RawMaterials.Add(rawMaterial);

            var result = await _unitOfWork.Commit();

            return addedRawMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedRawMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding raw material." };
        }

        public async Task<DatabaseOperationsResult> AddRawMaterials(List<CreateRawMaterialDTO> data)
        {
            var entityList = new List<RawMaterial>();

            foreach (var item in data)
            {
                var rawMaterial = new RawMaterial
                {
                    Name = item.Name,
                    Description = item.Description,
                    IsActive = item.IsActive,
                    CategoryID = item.CategoryID,
                    MinimumStockLevel = item.MinimumStockLevel,
                    PurchasePrice = item.PurchasePrice,
                    UnitOfMeasure = item.UnitOfMeasure
                };

                entityList.Add(rawMaterial);
            }

            var addedRawMaterials = await _unitOfWork.RawMaterials.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedRawMaterials is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedRawMaterials } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding raw materials." };
        }

        public async Task<DatabaseOperationsResult> UpdateRawMaterial(int id, CreateRawMaterialDTO data)
        {
            var rawMaterial = new RawMaterial
            {
                ID = id,
                Name = data.Name,
                Description = data.Description,
                IsActive = data.IsActive,
                CategoryID = data.CategoryID,
                MinimumStockLevel = data.MinimumStockLevel,
                PurchasePrice = data.PurchasePrice,
                UnitOfMeasure = data.UnitOfMeasure
            };

            var updatedRawMaterial = _unitOfWork.RawMaterials.Update(rawMaterial);

            var result = await _unitOfWork.Commit();

            return updatedRawMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedRawMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating raw material." };
        }

        public async Task<DatabaseOperationsResult> DeleteRawMaterial(int id)
        {
            var existingRawMaterial = await _unitOfWork.RawMaterials.Get(id);

            if (existingRawMaterial is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No raw material exist with id: {id}." };

            var deletedRawMaterial = _unitOfWork.RawMaterials.Delete(existingRawMaterial);

            var result = await _unitOfWork.Commit();

            return deletedRawMaterial is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedRawMaterial } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting raw material." };
        }
    }
}
