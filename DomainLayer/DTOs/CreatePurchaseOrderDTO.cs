using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreatePurchaseOrderDTO
    {
        [Required]
        public DateOnly ExpectedDeliveryDate { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Discount must be greater than zero.")]
        public double Discount { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Tax must be greater than zero.")]
        public double Tax { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Supplier id must be greater than zero.")]
        public int SupplierID { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Raw material id must be greater than zero.")]
        public int RawMaterialID { get; set; }
    }
}