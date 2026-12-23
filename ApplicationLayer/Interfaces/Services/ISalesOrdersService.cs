using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface ISalesOrdersService
    {
        Task<IEnumerable<SalesOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> CreateSalesOrder(CreateSalesOrderDTO data);
        Task<ProcessResult> ConfirmSalesOrder(int salesOrderID);
        Task<ProcessResult> CancelSalesOrder(int salesOrderID);
        Task<SalesOrderDetailsDTO> GetSalesOrderDetails(int salesOrderID);
    }
}