using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class BillOfMaterialItem
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [ForeignKey(nameof(BillOfMaterialID)), Required]
        public int BillOfMaterialID { get; set; }
        public BillOfMaterial? BillOfMaterial { get; set; }
        [ForeignKey(nameof(RawMaterialID)), Required]
        public int RawMaterialID { get; set; }
        public RawMaterial? RawMaterial { get; set; }
    }
}
