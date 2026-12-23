using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateSalesOrderDTO
    {
        [Required]
        public DateOnly ExpectedDeliveryDate { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Discount must be greater than zero.")]
        public double Discount { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Tax must be greater than zero.")]
        public double Tax { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Product id must be greater than zero.")]
        public int ProductID { get; set; }
    }
}