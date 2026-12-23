using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    public class Category
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public List<Product>? Products { get; set; }
        public List<RawMaterial>? RawMaterials { get; set; }
    }
}