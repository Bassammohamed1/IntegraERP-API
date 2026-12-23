using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateRawMaterialDTO
    {
        [Required, Length(3, 50)]
        public string Name { get; set; }
        [Required, Length(10, 100)]
        public string Description { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Unit of measure must be greater than zero.")]
        public UnitOfMeasure UnitOfMeasure { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Purchase price must be greater than zero.")]
        public double PurchasePrice { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Minimum stock level must be greater than zero.")]
        public int MinimumStockLevel { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Category id must be greater than zero.")]
        public int CategoryID { get; set; }
    }
}
