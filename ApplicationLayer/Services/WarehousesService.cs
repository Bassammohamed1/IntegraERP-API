using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class WarehousesService(IUnitOfWork unitOfWork) : IWarehousesService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Warehouse> GetByID(int id)
        {
            return await _unitOfWork.Warehouses.Get(id);
        }

        public async Task<Warehouse> GetByName(string name)
        {
            return await _unitOfWork.Warehouses.GetByPredicate(x => x.Name == name);
        }

        public async Task<IEnumerable<Warehouse>> GetAll(int pageNumber, int pageSize)
        {
            return await _unitOfWork.Warehouses.GetAll(pageNumber, pageSize, new List<Filter>(), null, null);
        }

        public async Task<DatabaseOperationsResult> AddWarehouse(CreateWarehouseDTO data)
        {
            var warehouse = new Warehouse
            {
                Name = data.Name,
                Address = data.Address,
                IsActive = data.IsActive
            };

            var addedWarehouse = await _unitOfWork.Warehouses.Add(warehouse);

            var result = await _unitOfWork.Commit();

            return addedWarehouse is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedWarehouse } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding warehouse." };
        }

        public async Task<DatabaseOperationsResult> AddWarehouses(List<CreateWarehouseDTO> data)
        {
            var entityList = new List<Warehouse>();

            foreach (var item in data)
            {
                var warehouse = new Warehouse
                {
                    Name = item.Name,
                    Address = item.Address,
                    IsActive = item.IsActive
                };

                entityList.Add(warehouse);
            }

            var addedWarehouses = await _unitOfWork.Warehouses.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedWarehouses is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedWarehouses } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding warehouses." };
        }

        public async Task<DatabaseOperationsResult> UpdateWarehouse(int id, CreateWarehouseDTO data)
        {
            var Warehouse = new Warehouse
            {
                ID = id,
                Name = data.Name,
                Address = data.Address,
                IsActive = data.IsActive
            };

            var updatedWarehouse = _unitOfWork.Warehouses.Update(Warehouse);

            var result = await _unitOfWork.Commit();

            return updatedWarehouse is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedWarehouse } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating warehouse." };
        }

        public async Task<DatabaseOperationsResult> DeleteWarehouse(int id)
        {
            var existingWarehouse = await _unitOfWork.Warehouses.Get(id);

            if (existingWarehouse is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No warehouse exist with id: {id}." };

            var deletedWarehouse = _unitOfWork.Warehouses.Delete(existingWarehouse);

            var result = await _unitOfWork.Commit();

            return deletedWarehouse is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedWarehouse } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting warehouse." };
        }
    }
}
