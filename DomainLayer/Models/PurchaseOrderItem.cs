using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class PurchaseOrderItem
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int Received { get; set; } = 0;
        [Required]
        public double UnitPrice { get; set; }
        [Required]
        public double Discount { get; set; }
        [Required]
        public double Tax { get; set; }
        public double Total => ((Quantity * UnitPrice) + Tax) - Discount;
        [ForeignKey(nameof(RawMaterialID)), Required]
        public int RawMaterialID { get; set; }
        public RawMaterial? RawMaterial { get; set; }
        [ForeignKey(nameof(PurchaseOrderID)), Required]
        public int PurchaseOrderID { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
    }
}
