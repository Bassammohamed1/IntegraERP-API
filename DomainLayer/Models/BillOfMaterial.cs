using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class BillOfMaterial
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int Version { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [ForeignKey(nameof(ProductID)), Required]
        public int ProductID { get; set; }
        public Product? Product { get; set; }
        public List<BillOfMaterialItem>? BillOfMaterialItems { get; set; }
    }
}
