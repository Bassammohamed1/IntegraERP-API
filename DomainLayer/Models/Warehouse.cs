using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    public class Warehouse
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public List<Stock>? Stocks { get; set; }
        public List<StockMovement>? StockMovements { get; set; }
        public List<GoodsReceipt>? GoodsReceipts { get; set; }
        public List<ProductionOrder>? ProductionOrders { get; set; }
        public List<MaterialConsumption>? MaterialConsumptions { get; set; }
        public List<ProductionOutput>? ProductionOutputs { get; set; }
    }
}