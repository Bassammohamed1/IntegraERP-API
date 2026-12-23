using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IProductsService
    {
        Task<Product> GetByID(int id);
        Task<Product> GetByName(string name);
        Task<IEnumerable<Product>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<DatabaseOperationsResult> AddProduct(CreateProductDTO data);
        Task<DatabaseOperationsResult> AddProducts(List<CreateProductDTO> data);
        Task<DatabaseOperationsResult> UpdateProduct(int id, CreateProductDTO data);
        Task<DatabaseOperationsResult> DeleteProduct(int id);
    }
}
