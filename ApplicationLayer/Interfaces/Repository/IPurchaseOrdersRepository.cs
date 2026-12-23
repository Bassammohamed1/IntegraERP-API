using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Interfaces.Repository
{
    public interface IPurchaseOrdersRepository : IRepository<PurchaseOrder>
    {
        Task<PurchaseOrder> GetPurchaseOrderWithAllDependencies(int purchaseOrderID);
    }
}