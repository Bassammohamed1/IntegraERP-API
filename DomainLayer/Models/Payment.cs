using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class Payment
    {
        [Key]
        public int ID { get; set; }
        public string PaymentNumber => $"P-{ID}";
        public string? CustomerID { get; set; }
        
        [Required]
        public DateTime PaymentDate { get; set; }
        [Required]
        public double Amount { get; set; }
        [Required]
        public PaymentMethods PaymentMethod { get; set; }
        [Required, Length(5, 75)]
        public string Notes { get; set; }
        [Required]
        public PaymentStatus PaymentStatus { get; set; }
        [ForeignKey(nameof(SupplierID))]
        public int? SupplierID { get; set; }
        public Supplier? Supplier { get; set; }
        [ForeignKey(nameof(SalesInvoiceID))]
        public int? SalesInvoiceID { get; set; }
        public SalesInvoice? SalesInvoice { get; set; }
    }
}
