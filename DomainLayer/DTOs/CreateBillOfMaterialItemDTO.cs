using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateBillOfMaterialItemDTO
    {
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Bill of material id must be greater than zero.")]
        public int BillOfMaterialID { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Raw material id must be greater than zero.")]
        public int RawMaterialID { get; set; }
    }
}
