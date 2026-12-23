using ApplicationLayer.Helpers;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface ISalesInvoicesService
    {
        Task<IEnumerable<SalesInvoice>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<ProcessResult> CreateSalesInvoice(int salesOrderID);
        Task<ProcessResult> CancelInvoice(int salesOrderID);
        Task<ProcessResult> CheckInvoiceDueDate(int salesOrderID);
        Task<ProcessResult> CheckInvoicesDueDate();
        Task<ProcessResult> GetInvoiceBalance(int salesInvoiceID);
        Task<ProcessResult> GetCustomerOutstandingBalance(string customerID);
    }
}
