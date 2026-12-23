using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class ProductionOutput
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        public DateOnly ProductionDate { get; set; }
        [ForeignKey(nameof(WarehouseID)), Required]
        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }
        [ForeignKey(nameof(ProductID)), Required]
        public int? ProductID { get; set; }
        public Product? Product { get; set; }
        [ForeignKey(nameof(ProductionOrderID)), Required]
        public int? ProductionOrderID { get; set; }
        public ProductionOrder? ProductionOrder { get; set; }
    }
}
