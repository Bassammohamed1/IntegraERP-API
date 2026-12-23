using ApplicationLayer.Helpers;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IProductionOrdersService
    {
        Task<IEnumerable<ProductionOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> CreateProductionOrder(int productID, int quantity);
        Task<ProcessResult> StartProduction(int productionOrderID);
        Task<ProcessResult> CompleteProduction(int productionOrderID);
        Task<ProcessResult> CancelProductionOrder(int productionOrderID);
    }
}
