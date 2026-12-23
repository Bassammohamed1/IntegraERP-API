using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class GoodsReceipt
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public DateOnly ReceiptDate { get; set; }
        [Required, Length(10, 50)]
        public string Notes { get; set; }
        [Required]
        public GoodsReceiptStatus GoodsReceiptStatus { get; set; }
        [ForeignKey(nameof(PurchaseOrderID)), Required]
        public int PurchaseOrderID { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        [ForeignKey(nameof(WarehouseID)), Required]
        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
