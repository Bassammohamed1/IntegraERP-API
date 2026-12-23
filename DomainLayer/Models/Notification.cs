using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class Notification
    {
        [Key]
        public int ID { get; set; }
        [MaxLength(100)]
        public string Title { get; set; }
        [MaxLength(250)]
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; } = false;
        [ForeignKey(nameof(ProductID))]
        public int? ProductID { get; set; }
        public Product? Product { get; set; }
        [ForeignKey(nameof(RawMaterialID))]
        public int? RawMaterialID { get; set; }
        public RawMaterial? RawMaterial { get; set; }
    }
}
