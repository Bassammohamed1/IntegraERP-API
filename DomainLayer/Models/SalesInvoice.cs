using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class SalesInvoice
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public DateOnly InvoiceDate { get; set; }
        [Required]
        public DateOnly DueDate { get; set; }
        [Required]
        public SalesInvoiceStatus SalesInvoiceStatus { get; set; }
        [Required]
        public double SubTotal { get; set; }
        [Required]
        public double TaxAmount { get; set; }
        [Required]
        public double TotalAmount { get; set; }
        [Required]
        public double PaidAmount { get; set; } = 0;
        [ForeignKey(nameof(CustomerID)), Required]
        public string CustomerID { get; set; }
        [ForeignKey(nameof(SalesOrderID)), Required]
        public int SalesOrderID { get; set; }
        public SalesOrder? SalesOrder { get; set; }
        public JournalEntry? JournalEntry { get; set; }
        public Payment? Payment { get; set; }
    }
}