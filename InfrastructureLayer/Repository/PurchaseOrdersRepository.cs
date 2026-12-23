using ApplicationLayer.Interfaces.Repository;
using DomainLayer.Models;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repository
{
    public class PurchaseOrdersRepository : Repository<PurchaseOrder>, IPurchaseOrdersRepository
    {
        private readonly AppDbContext _context;

        public PurchaseOrdersRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PurchaseOrder> GetPurchaseOrderWithAllDependencies(int purchaseOrderID)
        {
            return await _context.PurchaseOrders.Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItems).ThenInclude(poi => poi.RawMaterial)
                .FirstOrDefaultAsync(po => po.ID == purchaseOrderID);
        }
    }
}