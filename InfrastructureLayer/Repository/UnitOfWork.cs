using ApplicationLayer.Interfaces.Repository;
using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository.Interfaces;

namespace InfrastructureLayer.Repository
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Accounts = new Repository<Account>(context);
            BillOfMaterials = new Repository<BillOfMaterial>(context);
            BillOfMaterialItems = new Repository<BillOfMaterialItem>(context);
            Categories = new Repository<Category>(context);
            GoodsReceipts = new Repository<GoodsReceipt>(context);
            JournalEntries = new Repository<JournalEntry>(context);
            JournalEntryLines = new Repository<JournalEntryLine>(context);
            MaterialsConsumption = new Repository<MaterialConsumption>(context);
            Payments = new Repository<Payment>(context);
            Products = new Repository<Product>(context);
            ProductionOrders = new Repository<ProductionOrder>(context);
            ProductionOutputs = new Repository<ProductionOutput>(context);
            PurchaseOrders = new PurchaseOrdersRepository(context);
            PurchaseOrderItems = new Repository<PurchaseOrderItem>(context);
            RawMaterials = new Repository<RawMaterial>(context);
            SalesInvoices = new Repository<SalesInvoice>(context);
            SalesOrders = new SalesOrderRepository(context);
            SalesOrderItems = new Repository<SalesOrderItem>(context);
            Stocks = new Repository<Stock>(context);
            StockMovements = new Repository<StockMovement>(context);
            Suppliers = new Repository<Supplier>(context);
            Warehouses = new Repository<Warehouse>(context);
            Deliveries = new Repository<Delivery>(context);
            Notifications = new Repository<Notification>(context);
            UserConnections = new Repository<UserConnection>(context);
        }

        public IRepository<Account> Accounts { get; private set; }

        public IRepository<BillOfMaterial> BillOfMaterials { get; private set; }

        public IRepository<BillOfMaterialItem> BillOfMaterialItems { get; private set; }

        public IRepository<Category> Categories { get; private set; }

        public IRepository<GoodsReceipt> GoodsReceipts { get; private set; }

        public IRepository<JournalEntry> JournalEntries { get; private set; }

        public IRepository<JournalEntryLine> JournalEntryLines { get; private set; }

        public IRepository<MaterialConsumption> MaterialsConsumption { get; private set; }

        public IRepository<Payment> Payments { get; private set; }

        public IRepository<Product> Products { get; private set; }

        public IRepository<ProductionOrder> ProductionOrders { get; private set; }

        public IRepository<ProductionOutput> ProductionOutputs { get; private set; }

        public IPurchaseOrdersRepository PurchaseOrders { get; private set; }

        public IRepository<PurchaseOrderItem> PurchaseOrderItems { get; private set; }

        public IRepository<RawMaterial> RawMaterials { get; private set; }

        public IRepository<SalesInvoice> SalesInvoices { get; private set; }

        public ISalesOrderRepository SalesOrders { get; private set; }

        public IRepository<SalesOrderItem> SalesOrderItems { get; private set; }

        public IRepository<Stock> Stocks { get; private set; }

        public IRepository<StockMovement> StockMovements { get; private set; }

        public IRepository<Supplier> Suppliers { get; private set; }

        public IRepository<Warehouse> Warehouses { get; private set; }

        public IRepository<Delivery> Deliveries { get; private set; }

        public IRepository<Notification> Notifications { get; private set; }

        public IRepository<UserConnection> UserConnections { get; private set; }

        public async Task<int> Commit()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}