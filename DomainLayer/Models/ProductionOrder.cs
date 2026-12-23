using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class ProductionOrder
    {
        [Key]
        public int ID { get; set; }
        public string OrderNumber => $"PO-{ID}";
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int ProducedQuantity { get; set; } = 0;
        [Required]
        public DateOnly OrderDate { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly CompletionDate { get; set; }
        [Required]
        public ProductionOrderStatus ProductionOrderStatus { get; set; }
        [Required, Length(10, 50)]
        public string Notes { get; set; }
        [ForeignKey(nameof(ProductID)), Required]
        public int ProductID { get; set; }
        public Product? Product { get; set; }
        [ForeignKey(nameof(WarehouseID)), Required]
        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }
        public List<MaterialConsumption>? MaterialConsumptions { get; set; }
        public ProductionOutput? ProductionOutput { get; set; }
    }
}
