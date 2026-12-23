using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class PurchaseOrder
    {
        [Key]
        public int ID { get; set; }
        public string OrderNumber => $"PO-{ID}";
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Required]
        public DateOnly ExpectedDeliveryDate { get; set; }
        [Required]
        public int TotalQuantity { get; set; } 
        [Required]
        public int ReceivedQuantity { get; set; } = 0;
        public string Notes { get; set; }
        [Required]
        public double SubTotal { get; set; }
        [Required]
        public double TaxAmount { get; set; }
        public double TotalAmount => SubTotal + TaxAmount;
        [Required]
        public PurchaseOrderStatus PurchaseOrderStatus { get; set; } = 0;
        [ForeignKey(nameof(SupplierID)), Required]
        public int SupplierID { get; set; }
        public Supplier? Supplier { get; set; }
        public List<PurchaseOrderItem>? PurchaseOrderItems { get; set; }
    }
}
