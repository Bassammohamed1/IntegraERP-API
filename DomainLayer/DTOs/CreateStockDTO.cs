using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateStockDTO
    {
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Reserved quantity must be greater than zero.")]
        public int ReservedQuantity { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Raw Material id must be greater than zero.")]
        public int? RawMaterialID { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Product id must be greater than zero.")]
        public int? ProductID { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Warehouse id must be greater than zero.")]
        public int WarehouseID { get; set; }
    }
}
