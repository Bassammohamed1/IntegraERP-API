using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreatePaymentDTO
    {
        [Range(0, int.MaxValue, ErrorMessage = "Supplier id must be greater than zero.")]
        public int SupplierID { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Sales invoice id must be greater than zero.")]
        public int SalesInvoiceID { get; set; }
        public string CustomerID { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public double Amount { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Payment method must be greater than zero.")]
        public PaymentMethods PaymentMethod { get; set; }
        [Required]
        public bool IsPurchaseTransfer { get; set; }
    }
}
