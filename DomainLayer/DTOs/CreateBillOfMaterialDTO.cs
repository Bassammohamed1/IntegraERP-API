using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateBillOfMaterialDTO
    {
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Version must be greater than zero.")]
        public int Version { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Product id must be greater than zero.")]
        public int ProductID { get; set; }
    }
}
