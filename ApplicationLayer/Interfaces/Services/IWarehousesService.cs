using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IWarehousesService
    {
        Task<Warehouse> GetByID(int id);
        Task<Warehouse> GetByName(string name);
        Task<IEnumerable<Warehouse>> GetAll(int pageNumber, int pageSize);
        Task<DatabaseOperationsResult> AddWarehouse(CreateWarehouseDTO data);
        Task<DatabaseOperationsResult> AddWarehouses(List<CreateWarehouseDTO> data);
        Task<DatabaseOperationsResult> UpdateWarehouse(int id, CreateWarehouseDTO data);
        Task<DatabaseOperationsResult> DeleteWarehouse(int id);
    }
}
