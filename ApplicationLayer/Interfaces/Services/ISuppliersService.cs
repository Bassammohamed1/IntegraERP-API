using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface ISuppliersService
    {
        Task<Supplier> GetByID(int id);
        Task<Supplier> GetByName(string name);
        Task<IEnumerable<Supplier>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<DatabaseOperationsResult> AddSupplier(CreateSupplierDTO data);
        Task<DatabaseOperationsResult> AddSuppliers(List<CreateSupplierDTO> data);
        Task<DatabaseOperationsResult> UpdateSupplier(int id, CreateSupplierDTO data);
        Task<DatabaseOperationsResult> DeleteSupplier(int id);
    }
}
