using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Interfaces.Repository
{
    public interface ISalesOrderRepository : IRepository<SalesOrder>
    {
        Task<SalesOrder> GetSalesOrderWithAllDependencies(int salesOrderID);
    }
}
