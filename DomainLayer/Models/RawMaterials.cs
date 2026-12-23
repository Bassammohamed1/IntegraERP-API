using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class RawMaterial
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public UnitOfMeasure UnitOfMeasure { get; set; }
        [Required]
        public double PurchasePrice { get; set; }
        [Required]
        public int MinimumStockLevel { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [ForeignKey(nameof(CategoryID)),Required]
        public int CategoryID { get; set; }
        public Category? Category { get; set; }
        public PurchaseOrderItem? PurchaseOrderItem { get; set; }
        public List<BillOfMaterialItem>? BillOfMaterialItems { get; set; }
        public List<MaterialConsumption>? MaterialConsumptions { get; set; }
        public List<StockMovement>? StockMovements { get; set; }
        public List<Notification>? Notifications { get; set; }
    }
}
