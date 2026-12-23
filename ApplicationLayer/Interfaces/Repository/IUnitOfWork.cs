using ApplicationLayer.Interfaces.Repository;
using DomainLayer.Models;

namespace InfrastructureLayer.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Account> Accounts { get; }
        IRepository<BillOfMaterial> BillOfMaterials { get; }
        IRepository<BillOfMaterialItem> BillOfMaterialItems { get; }
        IRepository<Category> Categories { get; }
        IRepository<GoodsReceipt> GoodsReceipts { get; }
        IRepository<JournalEntry> JournalEntries { get; }
        IRepository<JournalEntryLine> JournalEntryLines { get; }
        IRepository<MaterialConsumption> MaterialsConsumption { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Product> Products { get; }
        IRepository<ProductionOrder> ProductionOrders { get; }
        IRepository<ProductionOutput> ProductionOutputs { get; }
        IPurchaseOrdersRepository PurchaseOrders { get; }
        IRepository<PurchaseOrderItem> PurchaseOrderItems { get; }
        IRepository<RawMaterial> RawMaterials { get; }
        IRepository<SalesInvoice> SalesInvoices { get; }
        ISalesOrderRepository SalesOrders { get; }
        IRepository<SalesOrderItem> SalesOrderItems { get; }
        IRepository<Stock> Stocks { get; }
        IRepository<StockMovement> StockMovements { get; }
        IRepository<Supplier> Suppliers { get; }
        IRepository<Warehouse> Warehouses { get; }
        IRepository<Delivery> Deliveries { get; }
        IRepository<Notification> Notifications { get; }
        IRepository<UserConnection> UserConnections { get; }
        Task<int> Commit();
    }
}