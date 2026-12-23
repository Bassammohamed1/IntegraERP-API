using ApplicationLayer.Interfaces.Repository;
using DomainLayer.Models;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repository
{
    public class SalesOrderRepository : Repository<SalesOrder>, ISalesOrderRepository
    {
        private readonly AppDbContext _context;

        public SalesOrderRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<SalesOrder> GetSalesOrderWithAllDependencies(int salesOrderID)
        {
            return await _context.SalesOrders.Include(so => so.Delivery).Include(so => so.SalesInvoice)
                .Include(so => so.SalesOrderItems).ThenInclude(soi => soi.Product).FirstOrDefaultAsync(so => so.ID == salesOrderID);
        }
    }
}
