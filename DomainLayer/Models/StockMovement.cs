using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class StockMovement
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public MovementType MovementType { get; set; }
        [Required]
        public string ReferenceNumber { get; set; }
        [Required]
        public string Notes { get; set; }
        [Required]
        public DateTime MovementDate { get; set; } = DateTime.Now;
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