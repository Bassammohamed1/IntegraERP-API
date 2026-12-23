using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class SalesOrderItem
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int Delivered { get; set; } = 0;
        [Required]
        public double UnitPrice { get; set; }
        [Required]
        public double Discount { get; set; }
        [Required]
        public double Tax { get; set; }
        public double Total => ((Quantity * UnitPrice) + Tax) - Discount;
        [ForeignKey(nameof(ProductID)), Required]
        public int ProductID { get; set; }
        public Product? Product { get; set; }
        [ForeignKey(nameof(SalesOrderID)), Required]
        public int SalesOrderID { get; set; }
        public SalesOrder? SalesOrder { get; set; }
    }
}
