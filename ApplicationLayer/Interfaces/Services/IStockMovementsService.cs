using ApplicationLayer.Helpers;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IStockMovementsService
    {
        Task<IEnumerable<StockMovement>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> GetProductStockMovements(int productID);
        Task<ProcessResult> GetRawMaterialStockMovements(int rawMaterialID);
    }
}
