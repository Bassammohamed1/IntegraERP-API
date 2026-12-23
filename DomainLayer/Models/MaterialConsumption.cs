using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class MaterialConsumption
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public DateOnly ConsumptionDate { get; set; }
        [Required, Length(10, 75)]
        public string Notes { get; set; }
        [ForeignKey(nameof(RawMaterialID)), Required]
        public int RawMaterialID { get; set; }
        public RawMaterial? RawMaterial { get; set; }
        [ForeignKey(nameof(ProductionOrderID)), Required]
        public int ProductionOrderID { get; set; }
        public ProductionOrder? ProductionOrder { get; set; }
        [ForeignKey(nameof(WarehouseID)), Required]
        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
