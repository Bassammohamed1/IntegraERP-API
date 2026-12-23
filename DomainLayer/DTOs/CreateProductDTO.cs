using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateProductDTO
    {
        [Required, Length(4, 35)]
        public string Name { get; set; }
        [Required, Length(15, 75)]
        public string Description { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Unit of measure must be greater than zero.")]
        public UnitOfMeasure UnitOfMeasure { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Selling price must be greater than zero.")]
        public double SellingPrice { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Cost price must be greater than zero.")]
        public double CostPrice { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Category id must be greater than zero.")]
        public int CategoryID { get; set; }
    }
}
