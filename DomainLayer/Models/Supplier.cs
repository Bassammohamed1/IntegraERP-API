using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    public class Supplier
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public List<PurchaseOrder>? PurchaseOrders { get; set; }
        public Payment? Payment { get; set; }
    }
}
