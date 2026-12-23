using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class SuppliersService(IUnitOfWork unitOfWork) : ISuppliersService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Supplier> GetByID(int id)
        {
            return await _unitOfWork.Suppliers.Get(id);
        }

        public async Task<Supplier> GetByName(string name)
        {
            return await _unitOfWork.Suppliers.GetByPredicate(x => x.Name == name);
        }

        public async Task<IEnumerable<Supplier>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
        {
            return await _unitOfWork.Suppliers.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
        }

        public async Task<DatabaseOperationsResult> AddSupplier(CreateSupplierDTO data)
        {
            var supplier = new Supplier
            {
                Name = data.Name,
                Address = data.Address,
                Email = data.Email,
                IsActive = data.IsActive,
                Phone = data.Phone
            };

            var addedSupplier = await _unitOfWork.Suppliers.Add(supplier);

            var result = await _unitOfWork.Commit();

            return addedSupplier is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedSupplier } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding supplier." };
        }

        public async Task<DatabaseOperationsResult> AddSuppliers(List<CreateSupplierDTO> data)
        {
            var entityList = new List<Supplier>();

            foreach (var item in data)
            {
                var supplier = new Supplier
                {
                    Name = item.Name,
                    Address = item.Address,
                    Email = item.Email,
                    IsActive = item.IsActive,
                    Phone = item.Phone
                };

                entityList.Add(supplier);
            }

            var addedSuppliers = await _unitOfWork.Suppliers.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedSuppliers is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedSuppliers } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding suppliers." };
        }

        public async Task<DatabaseOperationsResult> UpdateSupplier(int id, CreateSupplierDTO data)
        {
            var supplier = new Supplier
            {
                ID = id,
                Name = data.Name,
                Address = data.Address,
                Email = data.Email,
                IsActive = data.IsActive,
                Phone = data.Phone
            };

            var updatedSupplier = _unitOfWork.Suppliers.Update(supplier);

            var result = await _unitOfWork.Commit();

            return updatedSupplier is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedSupplier } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating supplier." };
        }

        public async Task<DatabaseOperationsResult> DeleteSupplier(int id)
        {
            var existingSupplier = await _unitOfWork.Suppliers.Get(id);

            if (existingSupplier is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No supplier exist with id: {id}." };

            var deletedSupplier = _unitOfWork.Suppliers.Delete(existingSupplier);

            var result = await _unitOfWork.Commit();

            return deletedSupplier is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedSupplier } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting supplier." };
        }
    }
}
