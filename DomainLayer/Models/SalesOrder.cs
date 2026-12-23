using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class SalesOrder
    {
        [Key]
        public int ID { get; set; }
        public string OrderNumber => $"SO-{ID}";
        [Required]
        public DateOnly OrderDate { get; set; }
        [Required]
        public DateOnly ExpectedDeliveryDate { get; set; }
        [Required]
        public SalesOrderStatus SalesOrderStatus { get; set; }
        [Required]
        public int TotalQuantity { get; set; }
        [Required]
        public int DeliveredQuantity { get; set; } = 0;
        [Required]
        public double SubTotal { get; set; }
        [Required]
        public double TaxAmount { get; set; }
        public double TotalAmount => SubTotal + TaxAmount;
        [Required, Length(5, 75)]
        public string Notes { get; set; }
        [ForeignKey(nameof(CustomerID)), Required]
        public string CustomerID { get; set; }
        public List<SalesOrderItem>? SalesOrderItems { get; set; }
        public SalesInvoice? SalesInvoice { get; set; }
        public Delivery? Delivery { get; set; }
    }
}