using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IStocksService
    {
        Task<Stock> GetByID(int id);
        Task<IEnumerable<Stock>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<DatabaseOperationsResult> AddStock(CreateStockDTO data);
        Task<DatabaseOperationsResult> AddStocks(List<CreateStockDTO> data);
        Task<DatabaseOperationsResult> UpdateStock(int id, CreateStockDTO data);
        Task<DatabaseOperationsResult> DeleteStock(int id);
        Task<StockDetailsDTO> GetProductStock(int productID);
        Task<StockDetailsDTO> GetRawMaterialStock(int rawMaterialID);
        Task<ProcessResult> ReserveStock(int productID, int quantity);
        Task<ProcessResult> ReleaseReservedStock(int productID, int quantity);
        Task<ProcessResult> AdjustProductStock(int productID, int quantity, bool increase, string reason);
        Task<ProcessResult> AdjustRawMaterialStock(int rawMaterialID, int quantity, bool increase, string reason);
        Task<ProcessResult> CheckMaterialAvailability(int productionOrderID);
    }
}