using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IPurchaseOrdersService
    {
        Task<IEnumerable<PurchaseOrder>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> CreatePurchaseOrder(CreatePurchaseOrderDTO data);
        Task<ProcessResult> ApprovePurchaseOrder(int purchaseOrderID);
        Task<ProcessResult> CancelPurchaseOrder(int purchaseOrderID);
        Task<PurchaseOrderDetailsDTO> GetPurchaseOrderDetails(int purchaseOrderID);
    }
}