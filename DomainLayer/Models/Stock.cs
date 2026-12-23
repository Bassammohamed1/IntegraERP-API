using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class Stock
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int ReservedQuantity { get; set; } = 0;
        public int AvailableQuantity => Quantity - ReservedQuantity;
        [ForeignKey(nameof(RawMaterialID))]
        public int? RawMaterialID { get; set; }
        public RawMaterial? RawMaterial { get; set; }
        [ForeignKey(nameof(ProductID))]
        public int? ProductID { get; set; }
        public Product? Product { get; set; }
        [ForeignKey(nameof(WarehouseID)), Required]
        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
